
namespace Conexao4.App.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void Entrar_Clicked(
        object? sender, EventArgs e)
    {
        string usuario = UsuarioEntry.Text?.Trim() ?? "";
        string senha = SenhaEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(senha))
        {
            await DisplayAlertAsync(
                "Atenção",
                "Preencha usuário e senha.",
                "OK");

            return;
        }

        // Login temporário do administrador
        if (usuario == "admin" && senha == "1234")
        {
            await Navigation.PushAsync(new AdminPage());
            return;
        }

        // Acesso temporário do cliente
        await Shell.Current.GoToAsync("//cliente/inicio/home");
    }
}
