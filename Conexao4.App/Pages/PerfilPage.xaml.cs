namespace Conexao4.App.Pages;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    // Os dados vêm do usuário carregado no login (application-configuration do ABP)
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var usuario = ServiceHelper.Auth.Usuario;
        string nome = usuario?.NomeExibicao ?? "";

        NomeLabel.Text = nome;
        EmailLabel.Text = usuario?.Email ?? "";
        EmailLabel.IsVisible = !string.IsNullOrWhiteSpace(usuario?.Email) && usuario!.Email != nome;
        InicialLabel.Text = nome.Length > 0 ? nome[..1].ToUpperInvariant() : "?";
    }

    private async void MeusPedidos_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cliente/pedidos/meuspedidos");
    }

    private async void Sair_Clicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Sair da conta",
            "Deseja sair da sua conta?",
            "Sair",
            "Cancelar");

        if (!confirmar)
            return;

        await ServiceHelper.SairAsync();
    }
}
