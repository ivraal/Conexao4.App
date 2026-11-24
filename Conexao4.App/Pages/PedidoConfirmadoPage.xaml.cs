namespace Conexao4.App.Pages;

// Mostra o pedido que o back devolveu no finalizar-carrinho (não chama a API de novo)
public partial class PedidoConfirmadoPage : ContentPage
{
    private readonly PedidoDto _pedido;

    public PedidoConfirmadoPage(PedidoDto pedido)
    {
        InitializeComponent();

        _pedido = pedido;

        NumeroPedidoLabel.Text = $"#{pedido.Id}";
        PagamentoLabel.Text = $"Pagamento: {pedido.FormaPagamento.Texto()}";
        ModalidadeLabel.Text = $"Modalidade: {pedido.TipoPedido.Texto()}";
        TotalPedidoLabel.Text = $"Total: {pedido.TotalFormatado}";
        StatusLabel.Text = $"Status: {pedido.StatusTexto}";
    }

    // Volta a aba do carrinho para o início antes de trocar de aba,
    // pra essa tela não ficar empilhada lá
    private async Task IrParaAsync(string rota)
    {
        await Navigation.PopToRootAsync(false);
        await Shell.Current.GoToAsync(rota);
    }

    // Abre o acompanhamento do pedido no lugar desta tela
    private async void VerPedidos_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new DetalhePedidoPage(_pedido.Id));
        Navigation.RemovePage(this);
    }

    private async void VoltarCardapio_Clicked(object? sender, EventArgs e)
    {
        await IrParaAsync("//cliente/cardapio/cardapiopagina");
    }
}
