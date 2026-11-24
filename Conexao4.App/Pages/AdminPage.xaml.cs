namespace Conexao4.App.Pages;

public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();
    }

    // Recarrega ao voltar das outras telas do admin (um pedido pode ter mudado)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAsync();
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarAsync();
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/pedido/dashboard (o back já calcula tudo)
    private async Task CarregarAsync()
    {
        try
        {
            var dashboard = await ServiceHelper.Api.GetAsync<DashboardDto>("/api/app/pedido/dashboard");

            VendasHojeLabel.Text = Formato.Dinheiro(dashboard.VendasHoje);
            PedidosHojeLabel.Text = dashboard.PedidosHoje.ToString();
            PedidosPendentesLabel.Text = dashboard.PedidosPendentes.ToString();
            TicketMedioLabel.Text = Formato.Dinheiro(dashboard.TicketMedio);

            BindableLayout.SetItemsSource(TopProdutosStack, dashboard.TopProdutos.Take(5).ToList());
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
    }

    private async void GerenciarProdutos_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new GerenciarProdutosPage());
    }

    private async void CadastrarProduto_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CadastrarProdutoPage());
    }

    private async void GerenciarPedidos_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new GerenciarPedidosPage());
    }

    private async void Sair_Clicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Sair da conta",
            "Deseja sair do painel administrativo?",
            "Sair",
            "Cancelar");

        if (confirmar)
            await ServiceHelper.SairAsync();
    }
}
