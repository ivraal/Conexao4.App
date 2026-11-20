
using System;
using System.Globalization;

namespace Conexao4.App.Pages;

public partial class PedidoConfirmadoPage : ContentPage
{
    public PedidoConfirmadoPage(
        string numeroPedido,
        string pagamento,
        string modalidade,
        decimal total)
    {
        InitializeComponent();

        NumeroPedidoLabel.Text = $"#{numeroPedido}";
        PagamentoLabel.Text = $"Pagamento: {pagamento}";
        ModalidadeLabel.Text = $"Modalidade: {modalidade}";

        TotalPedidoLabel.Text = "Total: " +
            total.ToString("C", new CultureInfo("pt-BR"));
    }


    private async void VerPedidos_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new MeusPedidosPage());
    }


    private async void VoltarCardapio_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
