namespace Conexao4.App.Services;

// As telas são criadas com "new" (Navigation.PushAsync(new ...)), então não recebem
// os serviços pelo construtor. Este helper pega os serviços registrados no MauiProgram.
public static class ServiceHelper
{
    public static T Get<T>() where T : notnull =>
        IPlatformApplication.Current!.Services.GetRequiredService<T>();

    public static ApiService Api => Get<ApiService>();
    public static AuthService Auth => Get<AuthService>();

    // Depois do login: admin vai pro painel, cliente vai pras abas.
    // Abas do cliente: TabBar "cliente" > Tab "inicio" > ShellContent "home" (AppShell.xaml)
    public static Task IrParaInicioAsync() =>
        Shell.Current.GoToAsync(Auth.IsAdmin ? "//admin" : "//cliente/inicio/home");

    // Apaga o token e volta pro login
    public static Task SairAsync()
    {
        Auth.Sair();
        return Shell.Current.GoToAsync("//login");
    }

    // Mostra o erro num alerta. ApiException já vem com a mensagem pronta;
    // qualquer outro erro mostra uma mensagem genérica.
    public static async Task MostrarErroAsync(Exception ex)
    {
        string mensagem = ex is ApiException
            ? ex.Message
            : "Ocorreu um erro inesperado. Tente novamente.";

        System.Diagnostics.Debug.WriteLine(ex);

        var pagina = Shell.Current?.CurrentPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        if (pagina != null)
            await MainThread.InvokeOnMainThreadAsync(() => pagina.DisplayAlertAsync("Ops!", mensagem, "OK"));
    }
}
