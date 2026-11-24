using System.Text.Json;

namespace Conexao4.App.Services;

// Login, cadastro e dados do usuário logado
public class AuthService
{
    private readonly ApiService _api;

    public AuthService(ApiService api)
    {
        _api = api;
    }

    // Preenchido depois do login (ou ao abrir o app com sessão salva)
    public UsuarioAtual? Usuario { get; private set; }

    public bool EstaLogado => Usuario != null;
    public bool IsAdmin => Usuario?.IsAdmin == true;

    // POST /connect/token (grant password). O campo username aceita usuário ou e-mail.
    public async Task<UsuarioAtual> LoginAsync(string usuario, string senha)
    {
        var token = await _api.PostFormAsync<TokenResposta>("/connect/token", new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = ApiConfig.ClientId,
            ["username"] = usuario,
            ["password"] = senha,
            ["scope"] = ApiConfig.Scope
        });

        await TokenStore.SalvarAsync(token.AccessToken, token.RefreshToken);

        return await CarregarUsuarioAsync()
            ?? throw new ApiException("Não foi possível carregar seus dados. Tente novamente.");
    }

    // POST /api/account/register e depois já faz o login
    public async Task<UsuarioAtual> CadastrarAsync(string email, string senha)
    {
        await _api.PostAsync("/api/account/register", new
        {
            userName = email,
            emailAddress = email,
            password = senha,
            appName = "Conexao4"
        });

        return await LoginAsync(email, senha);
    }

    // Ao abrir o app: se tiver token salvo e ainda válido, carrega o usuário.
    // Retorna false se precisar fazer login de novo.
    public async Task<bool> RestaurarSessaoAsync()
    {
        if (string.IsNullOrEmpty(await TokenStore.ObterAccessTokenAsync()))
            return false;

        try
        {
            return await CarregarUsuarioAsync() != null;
        }
        catch (ApiException)
        {
            return false;
        }
    }

    // GET /api/abp/application-configuration
    // currentUser traz nome e e-mail; auth.grantedPolicies diz quais permissões o usuário tem.
    public async Task<UsuarioAtual?> CarregarUsuarioAsync()
    {
        var config = await _api.GetAsync<JsonElement>("/api/abp/application-configuration");

        var atual = config.GetProperty("currentUser");
        if (!atual.GetProperty("isAuthenticated").GetBoolean())
        {
            // Token inválido ou vencido
            Sair();
            return null;
        }

        bool isAdmin =
            config.TryGetProperty("auth", out var auth) &&
            auth.TryGetProperty("grantedPolicies", out var permissoes) &&
            permissoes.TryGetProperty(ApiConfig.PermissaoAdmin, out var temPermissao) &&
            temPermissao.ValueKind == JsonValueKind.True;

        Usuario = new UsuarioAtual
        {
            UserName = Texto(atual, "userName"),
            Nome = Texto(atual, "name"),
            Email = Texto(atual, "email"),
            IsAdmin = isAdmin
        };

        return Usuario;
    }

    public void Sair()
    {
        TokenStore.Limpar();
        Usuario = null;
    }

    private static string? Texto(JsonElement elemento, string propriedade) =>
        elemento.TryGetProperty(propriedade, out var valor) && valor.ValueKind == JsonValueKind.String
            ? valor.GetString()
            : null;
}
