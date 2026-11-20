
using System;
using System.Collections.Generic;
using Conexao4.App.Models;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class GerenciarProdutosPage : ContentPage
{
    private readonly List<Produto> _produtos;

    public GerenciarProdutosPage()
    {
        InitializeComponent();

        // Carrega os produtos que já usamos no cardápio
        _produtos = DadosSimulados.ObterProdutos();

        AtualizarLista();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        AtualizarLista();
    }
    private void AtualizarLista()
    {
        ListaProdutos.ItemsSource = null;
        ListaProdutos.ItemsSource = _produtos.ToList();
    }

    private async void CadastrarProduto_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new CadastrarProdutoPage());
    }

    private async void EditarProduto_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is Produto produto)
        {
            await Navigation.PushAsync(
                new CadastrarProdutoPage(produto));

            AtualizarLista();
        }
    }

    private async void ExcluirProduto_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is Produto produto)
        {
            bool confirmar = await DisplayAlertAsync(
                "Excluir Produto",
                $"Deseja realmente excluir {produto.Nome}?",
                "Excluir",
                "Cancelar");

            if (!confirmar)
                return;

            _produtos.Remove(produto);

            AtualizarLista();

            await DisplayAlertAsync(
                "Produto excluído",
                $"{produto.Nome} foi removido da lista.",
                "OK");
        }
    }
}
