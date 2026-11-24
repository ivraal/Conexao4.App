namespace Conexao4.App.Pages;

public partial class LoginPage : ContentPage
{
    private bool _carregando;

    public LoginPage()
    {
        InitializeComponent();
    }

    // Ao voltar pro login (ex.: depois de sair), limpa a senha digitada
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SenhaEntry.Text = "";
    }

    private async void Entrar_Clicked(object? sender, EventArgs e)
    {
        // Evita clique duplo enquanto a requisição está em andamento
        if (_carregando)
            return;

        string usuario = UsuarioEntry.Text?.Trim() ?? "";
        string senha = SenhaEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(senha))
        {
            await DisplayAlertAsync("Atenção", "Preencha usuário e senha.", "OK");
            return;
        }

        DefinirCarregando(true);
        try
        {
            await ServiceHelper.Auth.LoginAsync(usuario, senha);

            // Fecha o teclado antes de trocar de tela
            await SenhaEntry.HideSoftInputAsync(CancellationToken.None);
            await ServiceHelper.IrParaInicioAsync();
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            DefinirCarregando(false);
        }
    }

    private async void Cadastrar_Tapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("cadastro");
    }

    private async void EsqueciSenha_Tapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync(
            "Esqueci minha senha",
            "Para redefinir sua senha, fale com a equipe da Conexão 4 no balcão.",
            "OK");
    }

    private void DefinirCarregando(bool carregando)
    {
        _carregando = carregando;
        EntrarButton.IsEnabled = !carregando;
        EntrarButton.Text = carregando ? "Entrando..." : "Entrar";
    }
}
