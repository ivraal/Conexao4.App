namespace Conexao4.App.Services;

public static class ApiConfig
{
    // O emulador Android enxerga o PC pelo IP especial 10.0.2.2.
    // Num celular físico, troque pelo IP do PC na rede (ex.: http://192.168.0.10:5000)
    // e libere a porta 5000 no firewall do Windows.
    public static string BaseUrl =>
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5000"
            : "http://localhost:5000";

    // Client cadastrado no OpenIddict do back (aceita login por usuário e senha)
    public const string ClientId = "Conexao4_App";
    public const string Scope = "Conexao4 offline_access roles";

    // Permissão que identifica o administrador
    public const string PermissaoAdmin = "Conexao4.Pedidos.Gerenciar";
}
