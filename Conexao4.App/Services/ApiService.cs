using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Conexao4.App.Services;

// Único ponto do app que conversa com a API.
// - coloca o token (Authorization: Bearer) em todas as chamadas;
// - converte o JSON (camelCase) para as classes de Models/Dtos.cs;
// - transforma os erros do ABP ({ error: { message } }) em ApiException;
// - se o token vencer (401), tenta renovar com o refresh_token; se não der, volta pro login.
public class ApiService
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly SemaphoreSlim _renovando = new(1, 1);

    public ApiService()
    {
        // UseCookies = false: o app se identifica só pelo token Bearer.
        // Se o HttpClient guardasse os cookies que o ABP manda (XSRF-TOKEN),
        // o ABP passaria a exigir o token antiforgery (proteção de navegador)
        // e todo POST/PUT/DELETE voltaria 400.
        var handler = new HttpClientHandler { UseCookies = false };

        _http = new HttpClient(handler)
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(20)
        };
    }

    // ---------- Métodos usados pelas telas ----------

    public async Task<T> GetAsync<T>(string rota)
    {
        var resposta = await EnviarAsync(() => new HttpRequestMessage(HttpMethod.Get, rota));
        return await LerAsync<T>(resposta);
    }

    public async Task<T> PostAsync<T>(string rota, object? corpo = null)
    {
        var resposta = await EnviarAsync(() => CriarComCorpo(HttpMethod.Post, rota, corpo));
        return await LerAsync<T>(resposta);
    }

    public async Task PostAsync(string rota, object? corpo = null)
    {
        using var resposta = await EnviarAsync(() => CriarComCorpo(HttpMethod.Post, rota, corpo));
    }

    public async Task<T> PutAsync<T>(string rota, object corpo)
    {
        var resposta = await EnviarAsync(() => CriarComCorpo(HttpMethod.Put, rota, corpo));
        return await LerAsync<T>(resposta);
    }

    public async Task DeleteAsync(string rota)
    {
        using var resposta = await EnviarAsync(() => new HttpRequestMessage(HttpMethod.Delete, rota));
    }

    // POST form-urlencoded sem token. Usado só pelo /connect/token (login e renovação).
    public async Task<T> PostFormAsync<T>(string rota, Dictionary<string, string> campos)
    {
        var resposta = await EnviarAsync(
            () => new HttpRequestMessage(HttpMethod.Post, rota) { Content = new FormUrlEncodedContent(campos) },
            usarToken: false);
        return await LerAsync<T>(resposta);
    }

    // ---------- Funcionamento interno ----------

    private static HttpRequestMessage CriarComCorpo(HttpMethod metodo, string rota, object? corpo)
    {
        var requisicao = new HttpRequestMessage(metodo, rota);
        if (corpo != null)
            requisicao.Content = JsonContent.Create(corpo, corpo.GetType(), options: Json);
        return requisicao;
    }

    // Recebe uma função que cria a requisição porque, se o token for renovado,
    // a mesma chamada precisa ser enviada de novo (uma HttpRequestMessage só pode ser usada uma vez).
    private async Task<HttpResponseMessage> EnviarAsync(Func<HttpRequestMessage> criarRequisicao, bool usarToken = true)
    {
        var resposta = await EnviarUmaVezAsync(criarRequisicao(), usarToken);

        if (resposta.StatusCode == HttpStatusCode.Unauthorized && usarToken)
        {
            resposta.Dispose();

            if (await RenovarTokenAsync())
                resposta = await EnviarUmaVezAsync(criarRequisicao(), usarToken);

            if (resposta.StatusCode == HttpStatusCode.Unauthorized)
            {
                resposta.Dispose();
                await SessaoExpiradaAsync();
                throw new ApiException("Sua sessão expirou. Entre novamente.", HttpStatusCode.Unauthorized);
            }
        }

        if (!resposta.IsSuccessStatusCode)
        {
            string mensagem = await LerMensagemDeErroAsync(resposta);
            var status = resposta.StatusCode;
            resposta.Dispose();
            throw new ApiException(mensagem, status);
        }

        return resposta;
    }

    private async Task<HttpResponseMessage> EnviarUmaVezAsync(HttpRequestMessage requisicao, bool usarToken)
    {
        using (requisicao)
        {
            if (usarToken)
            {
                string? token = await TokenStore.ObterAccessTokenAsync();
                if (!string.IsNullOrEmpty(token))
                    requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                return await _http.SendAsync(requisicao);
            }
            catch (TaskCanceledException ex)
            {
                throw new ApiException("O servidor demorou para responder. Tente novamente.", null, ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("Não foi possível conectar ao servidor. Verifique sua conexão.", null, ex);
            }
        }
    }

    // Pede um access_token novo usando o refresh_token salvo no login
    private async Task<bool> RenovarTokenAsync()
    {
        await _renovando.WaitAsync();
        try
        {
            string? refresh = await TokenStore.ObterRefreshTokenAsync();
            if (string.IsNullOrEmpty(refresh))
                return false;

            var campos = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = ApiConfig.ClientId,
                ["refresh_token"] = refresh
            };

            using var requisicao = new HttpRequestMessage(HttpMethod.Post, "/connect/token")
            {
                Content = new FormUrlEncodedContent(campos)
            };
            using var resposta = await _http.SendAsync(requisicao);
            if (!resposta.IsSuccessStatusCode)
                return false;

            var token = await resposta.Content.ReadFromJsonAsync<TokenResposta>(Json);
            if (string.IsNullOrEmpty(token?.AccessToken))
                return false;

            await TokenStore.SalvarAsync(token.AccessToken, token.RefreshToken);
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            _renovando.Release();
        }
    }

    private static async Task SessaoExpiradaAsync()
    {
        TokenStore.Limpar();
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (Shell.Current != null)
                await Shell.Current.GoToAsync("//login");
        });
    }

    private static async Task<T> LerAsync<T>(HttpResponseMessage resposta)
    {
        using (resposta)
        {
            var resultado = await resposta.Content.ReadFromJsonAsync<T>(Json);
            return resultado ?? throw new ApiException("O servidor retornou uma resposta vazia.");
        }
    }

    // O ABP devolve erros assim: { "error": { "message": "...", "validationErrors": [ { "message": "..." } ] } }
    // O /connect/token devolve assim: { "error": "invalid_grant", "error_description": "..." }
    private static async Task<string> LerMensagemDeErroAsync(HttpResponseMessage resposta)
    {
        try
        {
            string texto = await resposta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(texto);

            if (doc.RootElement.TryGetProperty("error", out var erro))
            {
                if (erro.ValueKind == JsonValueKind.String)
                    return erro.GetString() == "invalid_grant"
                        ? "E-mail ou senha inválidos."
                        : "Não foi possível entrar. Tente novamente.";

                if (erro.TryGetProperty("validationErrors", out var validacoes) &&
                    validacoes.ValueKind == JsonValueKind.Array &&
                    validacoes.GetArrayLength() > 0)
                {
                    var mensagens = validacoes.EnumerateArray()
                        .Select(v => v.TryGetProperty("message", out var m) ? m.GetString() : null)
                        .Where(m => !string.IsNullOrWhiteSpace(m));
                    return string.Join("\n", mensagens);
                }

                if (erro.TryGetProperty("message", out var mensagem) &&
                    !string.IsNullOrWhiteSpace(mensagem.GetString()))
                    return mensagem.GetString()!;
            }
        }
        catch (JsonException)
        {
            // resposta sem JSON: usa a mensagem padrão abaixo
        }

        return resposta.StatusCode switch
        {
            HttpStatusCode.Forbidden => "Você não tem permissão para fazer isso.",
            HttpStatusCode.NotFound => "Não encontrado.",
            _ => $"Erro no servidor ({(int)resposta.StatusCode}). Tente novamente."
        };
    }
}

// Resposta do /connect/token
public class TokenResposta
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = "";

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }
}
