namespace Conexao4.App.Pages;

public partial class CheckoutPage : ContentPage
{
    private readonly List<ItemPedidoDto> _itens;

    private FormaPagamento _pagamento = FormaPagamento.Pix;
    private TipoPedido _tipo = TipoPedido.Retirada;

    private bool _enviando;

    // Recebe os itens que já estavam na tela do carrinho (só para o resumo).
    // O total que vale é o que o back calcula ao finalizar.
    public CheckoutPage(List<ItemPedidoDto> itens)
    {
        InitializeComponent();

        _itens = itens;
        AtualizarResumo();
    }

    private void AtualizarResumo()
    {
        ResumoLabel.Text = string.Join("\n", _itens.Select(i => $"{i.Quantidade}x {i.NomeProduto}"));
        TotalLabel.Text = "Total: " + Formato.Dinheiro(_itens.Sum(i => i.Subtotal));
    }

    // O Value de cada RadioButton é o nome do enum (ex.: "Credito")
    private void Pagamento_Changed(object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton radio &&
            Enum.TryParse(radio.Value?.ToString(), out FormaPagamento forma))
            _pagamento = forma;
    }

    private void Modalidade_Changed(object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton radio &&
            Enum.TryParse(radio.Value?.ToString(), out TipoPedido tipo))
            _tipo = tipo;
    }

    private async void Confirmar_Clicked(object? sender, EventArgs e)
    {
        if (_enviando)
            return;

        string observacao = ObservacoesEditor.Text?.Trim() ?? "";

        bool confirmar = await DisplayAlertAsync(
            "Confirmar pedido",
            $"Pagamento: {_pagamento.Texto()}\n" +
            $"Modalidade: {_tipo.Texto()}\n" +
            $"Observações: {(observacao.Length == 0 ? "Nenhuma" : observacao)}",
            "Confirmar",
            "Voltar");

        if (!confirmar)
            return;

        _enviando = true;
        ConfirmarButton.IsEnabled = false;
        ConfirmarButton.Text = "Enviando pedido...";

        try
        {
            // POST /api/app/item-pedido/finalizar-carrinho
            // O back transforma os itens do carrinho num pedido com status Pendente,
            // calcula o total com o preço atual e devolve o pedido criado.
            var pedido = await ServiceHelper.Api.PostAsync<PedidoDto>(
                "/api/app/item-pedido/finalizar-carrinho",
                new FinalizarCarrinhoInput
                {
                    FormaPagamento = _pagamento,
                    TipoPedido = _tipo,
                    Observacao = observacao.Length == 0 ? null : observacao
                });

            // Abre a confirmação e tira o checkout da pilha:
            // assim o "voltar" não cai de novo nesta tela com o carrinho já vazio.
            await Navigation.PushAsync(new PedidoConfirmadoPage(pedido));
            Navigation.RemovePage(this);
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            _enviando = false;
            ConfirmarButton.IsEnabled = true;
            ConfirmarButton.Text = "Confirmar Pedido";
        }
    }
}
