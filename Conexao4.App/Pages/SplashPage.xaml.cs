namespace Conexao4.App.Pages;

// Primeira tela do app: confere se existe uma sessão salva
// e manda o usuário pro lugar certo (cardápio, painel admin ou login).
public partial class SplashPage : ContentPage
{
    private bool _verificado;

    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_verificado)
            return;
        _verificado = true;

        bool logado = await ServiceHelper.Auth.RestaurarSessaoAsync();

        if (logado)
            await ServiceHelper.IrParaInicioAsync();
        else
            await Shell.Current.GoToAsync("//login");
    }
}
