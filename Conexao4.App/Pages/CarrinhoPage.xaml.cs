namespace Conexao4.App.Pages;

// O carrinho fica salvo no back (itens sem pedido, ligados ao usuário logado).
// Por isso ele continua lá se o app fechar, e é o mesmo carrinho que o site mostra.
public partial class CarrinhoPage : ContentPage
{
    private List<ItemPedidoDto> _itens = new();

    // Evita dois cliques seguidos mandando duas requisições ao mesmo tempo
    private bool _ocupado;

    public CarrinhoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAsync(mostrarIndicador: _itens.Count == 0);
    }

    // GET /api/app/item-pedido
    private async Task CarregarAsync(bool mostrarIndicador = false)
    {
        CarregandoIndicator.IsRunning = mostrarIndicador;
        CarregandoIndicator.IsVisible = mostrarIndicador;

        try
        {
            var resultado = await ServiceHelper.Api.GetAsync<ListResult<ItemPedidoDto>>("/api/app/item-pedido");
            _itens = resultado.Items;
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

        AtualizarTela();
    }

    private void AtualizarTela()
    {
        ListaCarrinho.ItemsSource = null;
        ListaCarrinho.ItemsSource = _itens;

        decimal total = _itens.Sum(i => i.Subtotal);
        TotalLabel.Text = $"Total: {Formato.Dinheiro(total)}";

        ResumoBorder.IsVisible = _itens.Count > 0;
    }

    // Roda uma ação na API e recarrega o carrinho em seguida
    private async Task ExecutarAsync(Func<Task> acao)
    {
        if (_ocupado)
            return;

        _ocupado = true;
        try
        {
            await acao();
            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            _ocupado = false;
        }
    }

    // POST /api/app/item-pedido/{id}/alterar-quantidade?quantidade=N
    private Task AlterarQuantidadeAsync(ItemPedidoDto item, int quantidade) =>
        ServiceHelper.Api.PostAsync<ItemPedidoDto>(
            $"/api/app/item-pedido/{item.Id}/alterar-quantidade?quantidade={quantidade}");

    // DELETE /api/app/item-pedido/{id}
    private Task RemoverAsync(ItemPedidoDto item) =>
        ServiceHelper.Api.DeleteAsync($"/api/app/item-pedido/{item.Id}");

    private async void Aumentar_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: ItemPedidoDto item })
            await ExecutarAsync(() => AlterarQuantidadeAsync(item, item.Quantidade + 1));
    }

    private async void Diminuir_Clicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: ItemPedidoDto item })
            return;

        // O back aceita no mínimo 1; abaixo disso o item sai do carrinho
        if (item.Quantidade > 1)
            await ExecutarAsync(() => AlterarQuantidadeAsync(item, item.Quantidade - 1));
        else
            await ExecutarAsync(() => RemoverAsync(item));
    }

    private async void Remover_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: ItemPedidoDto item })
            await ExecutarAsync(() => RemoverAsync(item));
    }

    // POST /api/app/item-pedido/limpar-carrinho
    private async void Esvaziar_Clicked(object? sender, EventArgs e)
    {
        if (_itens.Count == 0)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Esvaziar carrinho",
            "Deseja remover todos os produtos?",
            "Sim",
            "Não");

        if (confirmar)
            await ExecutarAsync(() => ServiceHelper.Api.PostAsync("/api/app/item-pedido/limpar-carrinho"));
    }

    private async void Finalizar_Clicked(object? sender, EventArgs e)
    {
        if (_itens.Count == 0)
        {
            await DisplayAlertAsync("Carrinho vazio", "Adicione produtos antes de finalizar.", "OK");
            return;
        }

        await Navigation.PushAsync(new CheckoutPage(_itens));
    }

    private async void VerCardapio_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cliente/cardapio/cardapiopagina");
    }
}
