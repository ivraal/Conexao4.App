namespace Conexao4.App.Pages;

public partial class CadastroPage : ContentPage
{
    private bool _carregando;

    public CadastroPage()
    {
        InitializeComponent();
    }

    private async void Cadastrar_Clicked(object? sender, EventArgs e)
    {
        if (_carregando)
            return;

        string email = EmailEntry.Text?.Trim() ?? "";
        string senha = SenhaEntry.Text ?? "";
        string confirmar = ConfirmarSenhaEntry.Text ?? "";

        // Validações simples no app; as regras de senha completas são checadas pelo back
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            await DisplayAlertAsync("Atenção", "Informe um e-mail válido.", "OK");
            return;
        }

        if (senha.Length < 6)
        {
            await DisplayAlertAsync("Atenção", "A senha precisa ter pelo menos 6 caracteres.", "OK");
            return;
        }

        if (senha != confirmar)
        {
            await DisplayAlertAsync("Atenção", "As senhas não conferem.", "OK");
            return;
        }

        DefinirCarregando(true);
        try
        {
            // Cria a conta e já entra com ela
            await ServiceHelper.Auth.CadastrarAsync(email, senha);

            // Fecha o teclado antes de trocar de tela
            await ConfirmarSenhaEntry.HideSoftInputAsync(CancellationToken.None);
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

    private async void Voltar_Tapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void DefinirCarregando(bool carregando)
    {
        _carregando = carregando;
        CadastrarButton.IsEnabled = !carregando;
        CadastrarButton.Text = carregando ? "Criando conta..." : "Criar conta";
    }
}
