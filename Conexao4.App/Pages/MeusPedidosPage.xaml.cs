namespace Conexao4.App.Pages;

public partial class MeusPedidosPage : ContentPage
{
    private bool _carregouUmaVez;

    public MeusPedidosPage()
    {
        InitializeComponent();
    }

    // Recarrega sempre que a aba aparece (o status pode ter mudado pelo admin)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAsync(mostrarIndicador: !_carregouUmaVez);
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarAsync(mostrarIndicador: false);
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/pedido/meus-pedidos (já vem do mais novo pro mais antigo)
    private async Task CarregarAsync(bool mostrarIndicador)
    {
        CarregandoIndicator.IsRunning = mostrarIndicador;
        CarregandoIndicator.IsVisible = mostrarIndicador;

        try
        {
            var pedidos = await ServiceHelper.Api.GetAsync<List<PedidoDto>>("/api/app/pedido/meus-pedidos");
            ListaPedidos.ItemsSource = pedidos;
            VazioLabel.Text = "Você ainda não fez pedidos";
            _carregouUmaVez = true;
        }
        catch (Exception ex)
        {
            VazioLabel.Text = "Não foi possível carregar seus pedidos";
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            CarregandoIndicator.IsRunning = false;
            CarregandoIndicator.IsVisible = false;
        }
    }

    private async void VerDetalhes_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: PedidoDto pedido })
            await Navigation.PushAsync(new DetalhePedidoPage(pedido.Id));
    }

    private async void Pedido_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: PedidoDto pedido })
            await Navigation.PushAsync(new DetalhePedidoPage(pedido.Id));
    }
}
