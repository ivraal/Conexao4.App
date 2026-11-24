
using System;
using System.Globalization;
using System.Linq;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();
        AtualizarIndicadores();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AtualizarIndicadores();
    }

    private void AtualizarIndicadores()
    {
        // Produtos cadastrados
        var produtos = DadosSimulados.ObterProdutos();

        TotalProdutosLabel.Text =
            produtos.Count.ToString();

        // Pedidos registrados
        var pedidos = PedidoService.ObterPedidos();

        TotalPedidosLabel.Text =
            pedidos.Count.ToString();

        // Pedidos pendentes
        int pendentes = pedidos.Count(p =>
            string.Equals(
                p.Status,
                "Pendente",
                StringComparison.OrdinalIgnoreCase));

        PedidosPendentesLabel.Text =
            pendentes.ToString();


        // Calcula o valor total sem incluir pedidos cancelados
        decimal valorTotal = pedidos
            .Where(p => !string.Equals(
                p.Status,
                "Cancelado",
                StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Total);

        ValorPedidosLabel.Text =
            valorTotal.ToString(
                "C",
                new CultureInfo("pt-BR"));

    }

    private async void GerenciarProdutos_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new GerenciarProdutosPage());
    }

    private async void CadastrarProduto_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new CadastrarProdutoPage());
    }

    private async void GerenciarPedidos_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new GerenciarPedidosPage());
    }

    private async void Sair_Clicked(
        object? sender, EventArgs e)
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
