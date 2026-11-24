namespace Conexao4.App.Services;

// Guarda os tokens do login no SecureStorage (criptografado pelo Android).
// Assim o usuário continua logado depois de fechar o app.
public static class TokenStore
{
    private const string ChaveAccess = "access_token";
    private const string ChaveRefresh = "refresh_token";

    public static Task<string?> ObterAccessTokenAsync() => SecureStorage.Default.GetAsync(ChaveAccess);

    public static Task<string?> ObterRefreshTokenAsync() => SecureStorage.Default.GetAsync(ChaveRefresh);

    public static async Task SalvarAsync(string accessToken, string? refreshToken)
    {
        await SecureStorage.Default.SetAsync(ChaveAccess, accessToken);

        if (!string.IsNullOrEmpty(refreshToken))
            await SecureStorage.Default.SetAsync(ChaveRefresh, refreshToken);
    }

    public static void Limpar()
    {
        SecureStorage.Default.Remove(ChaveAccess);
        SecureStorage.Default.Remove(ChaveRefresh);
    }
}
