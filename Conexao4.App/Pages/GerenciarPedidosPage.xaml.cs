namespace Conexao4.App.Pages;

public partial class GerenciarPedidosPage : ContentPage
{
    // Opções do filtro: null = todos
    private static readonly (string Texto, StatusPedido? Status)[] Filtros =
    {
        ("Todos os pedidos", null),
        (StatusPedido.Pendente.Texto(), StatusPedido.Pendente),
        (StatusPedido.Confirmado.Texto(), StatusPedido.Confirmado),
        (StatusPedido.EmPreparo.Texto(), StatusPedido.EmPreparo),
        (StatusPedido.Pronto.Texto(), StatusPedido.Pronto),
        (StatusPedido.Entregue.Texto(), StatusPedido.Entregue),
        (StatusPedido.Cancelado.Texto(), StatusPedido.Cancelado)
    };

    private bool _ocupado;

    public GerenciarPedidosPage()
    {
        InitializeComponent();

        FiltroPicker.ItemsSource = Filtros.Select(f => f.Texto).ToList();
        FiltroPicker.SelectedIndex = 0; // dispara o primeiro carregamento
    }

    private StatusPedido? StatusSelecionado =>
        FiltroPicker.SelectedIndex > 0 ? Filtros[FiltroPicker.SelectedIndex].Status : null;

    private async void Filtro_Changed(object? sender, EventArgs e)
    {
        await CarregarAsync(mostrarIndicador: true);
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarAsync(mostrarIndicador: false);
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/pedido/todos?Status=N (sem Status = todos), mais novos primeiro
    private async Task CarregarAsync(bool mostrarIndicador)
    {
        CarregandoIndicator.IsRunning = mostrarIndicador;
        CarregandoIndicator.IsVisible = mostrarIndicador;

        try
        {
            string rota = "/api/app/pedido/todos?MaxResultCount=100";
            if (StatusSelecionado is StatusPedido status)
                rota += $"&Status={(int)status}";

            var resultado = await ServiceHelper.Api.GetAsync<PagedResult<PedidoDto>>(rota);
            ListaPedidos.ItemsSource = resultado.Items;
        }
        catch (Exception ex)
        {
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
        if (sender is not Button { CommandParameter: PedidoDto pedido })
            return;

        string itens = string.Join("\n", pedido.Itens.Select(i => $"{i.Quantidade}x {i.NomeProduto} ({i.SubtotalFormatado})"));
        string observacao = string.IsNullOrWhiteSpace(pedido.Observacao) ? "Nenhuma" : pedido.Observacao;

        await DisplayAlertAsync(
            $"Pedido #{pedido.Id}",
            $"Cliente: {pedido.ClienteTexto}\n" +
            $"Data: {pedido.DataTexto}\n" +
            $"Status: {pedido.StatusTexto}\n\n" +
            $"{itens}\n\n" +
            $"Total: {pedido.TotalFormatado}\n" +
            $"Pagamento: {pedido.FormaPagamento.Texto()}\n" +
            $"Modalidade: {pedido.TipoPedido.Texto()}\n" +
            $"Observações: {observacao}",
            "OK");
    }

    private async void Avancar_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: PedidoDto pedido })
            await AlterarStatusAsync(pedido, pedido.ProximoStatus);
    }

    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: PedidoDto pedido })
            await AlterarStatusAsync(pedido, StatusPedido.Cancelado);
    }

    // POST /api/app/pedido/{id}/alterar-status?status=N
    private async Task AlterarStatusAsync(PedidoDto pedido, StatusPedido novoStatus)
    {
        if (_ocupado)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Alterar status",
            $"Alterar o pedido #{pedido.Id} para \"{novoStatus.Texto()}\"?",
            "Confirmar",
            "Voltar");

        if (!confirmar)
            return;

        _ocupado = true;
        try
        {
            await ServiceHelper.Api.PostAsync<PedidoDto>(
                $"/api/app/pedido/{pedido.Id}/alterar-status?status={(int)novoStatus}");
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            _ocupado = false;
        }

        // Recarrega mesmo se der erro, pra mostrar o status real
        await CarregarAsync(mostrarIndicador: false);
    }
}
