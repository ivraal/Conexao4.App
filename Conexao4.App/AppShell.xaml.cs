
using CommunityToolkit.Maui.Alerts;
using Conexao4.App.Pages;

namespace Conexao4.App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(CardapioPage),
            typeof(CardapioPage));

        // Telas abertas por cima de outra (GoToAsync("cadastro"))
        Routing.RegisterRoute("cadastro", typeof(CadastroPage));
    }

    public static async Task DisplayToastAsync(string message)
    {
        var toast = Toast.Make(message);
        await toast.Show();
    }

    public static async Task DisplaySnackbarAsync(string message)
    {
        var snackbar = Snackbar.Make(message);
        await snackbar.Show();
    }
}
