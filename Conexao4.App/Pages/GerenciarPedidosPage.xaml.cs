
using System;
using System.Linq;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class GerenciarPedidosPage : ContentPage
{
    public GerenciarPedidosPage()
    {
        InitializeComponent();
        AtualizarLista();
    }

    // Carrega os pedidos registrados
    private void AtualizarLista()
    {
        ListaPedidos.ItemsSource = null;
        ListaPedidos.ItemsSource = PedidoService.ObterPedidos();
    }

    // Atualiza a lista sempre que voltar para esta tela
    protected override void OnAppearing()
    {
        base.OnAppearing();
        AtualizarLista();
    }

    // Exibe informações do pedido
    private async void VerDetalhes_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is PedidoSimulado pedido)
        {
            await DisplayAlertAsync(
                $"Pedido #{pedido.Numero}",
                $"Data: {pedido.DataFormatada}\n" +
                $"Total: {pedido.TotalFormatado}\n" +
                $"Status: {pedido.Status}",
                "OK");
        }
    }

    // Altera o status para Em preparo
    private async void EmPreparo_Clicked(object? sender, EventArgs e)
    {
        await AlterarStatus(sender, "Em preparo");
    }

    // Altera o status para Concluído
    private async void Concluir_Clicked(object? sender, EventArgs e)
    {
        await AlterarStatus(sender, "Concluído");
    }

    // Altera o status para Cancelado
    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        await AlterarStatus(sender, "Cancelado");
    }

    // Método compartilhado pelos três botões
    private async System.Threading.Tasks.Task AlterarStatus(
        object? sender, string novoStatus)
    {
        if (sender is not Button botao ||
            botao.CommandParameter is not PedidoSimulado pedido)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Alterar status",
            $"Alterar o pedido #{pedido.Numero} para {novoStatus}?",
            "Confirmar",
            "Voltar");

        if (!confirmar)
            return;

        bool atualizado = PedidoService.AtualizarStatus(
            pedido.Numero, novoStatus);

        if (atualizado)
        {
            AtualizarLista();

            await DisplayAlertAsync(
                "Status atualizado",
                $"Pedido #{pedido.Numero}: {novoStatus}",
                "OK");
        }
    }
}
