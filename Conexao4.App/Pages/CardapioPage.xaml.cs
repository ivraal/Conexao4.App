
using System;
using System.Collections.Generic;
using System.Linq;
using Conexao4.App.Models;
using Conexao4.App.Services;


namespace Conexao4.App.Pages;

public partial class CardapioPage : ContentPage
{
    private readonly List<Produto> _carrinho =
    CarrinhoService.Produtos;

    private string _categoriaSelecionada = "Todos";

    public CardapioPage()
    {
        InitializeComponent();
        AtualizarCardapio();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AtualizarCardapio();
    }

    private void AtualizarCardapio()
    {
        string busca = PesquisaBar.Text?.Trim() ?? "";

        var produtos = DadosSimulados.ObterProdutos()
            .Where(produto =>
            {
                string categoria = produto.Categoria ?? "";

                bool categoriaValida =
                    _categoriaSelecionada == "Todos" ||
                    (_categoriaSelecionada == "Bebidas"
                        ? categoria.Contains(
                            "Bebidas",
                            StringComparison.OrdinalIgnoreCase)
                        : categoria.Equals(
                            _categoriaSelecionada,
                            StringComparison.OrdinalIgnoreCase));

                bool buscaValida =
                    string.IsNullOrWhiteSpace(busca) ||
                    produto.Nome.Contains(
                        busca,
                        StringComparison.OrdinalIgnoreCase) ||
                    (produto.Descricao?.Contains(
                        busca,
                        StringComparison.OrdinalIgnoreCase) ?? false);

                return categoriaValida && buscaValida;
            })
            .ToList();

        ListaProdutos.ItemsSource = null;
        ListaProdutos.ItemsSource = produtos;

        ContadorLabel.Text =
            $"{produtos.Count} produto(s) encontrado(s)";

        AtualizarBotoesCategorias();
    }

    private void PesquisaBar_TextChanged(
        object? sender, TextChangedEventArgs e)
    {
        AtualizarCardapio();
    }

    private void Categoria_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button botao)
        {
            _categoriaSelecionada =
                botao.CommandParameter?.ToString() ?? "Todos";

            AtualizarCardapio();
        }
    }

    private void AtualizarBotoesCategorias()
    {
        Button[] botoes =
        {
            BtnTodos,
            BtnCafes,
            BtnBebidas,
            BtnDoces,
            BtnSalgados,
            BtnLanches,
            BtnEspeciais
        };

        foreach (Button botao in botoes)
        {
            bool selecionado =
                botao.CommandParameter?.ToString()
                == _categoriaSelecionada;

            botao.BackgroundColor =
                Color.FromArgb(
                    selecionado ? "#E87508" : "#FFFFFF");

            botao.TextColor =
                Color.FromArgb(
                    selecionado ? "#FFFFFF" : "#74452B");

            botao.BorderColor =
                Color.FromArgb("#D8A064");

            botao.BorderWidth = 1;
        }
    }


    private async void AbrirCarrinho_Clicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//cliente/carrinho/carrinhopagina");
    }


    private async void AdicionarCarrinho_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is Produto produto)
        {
            await Navigation.PushAsync(
                new DetalheProdutoPage(produto, _carrinho));
        }
    }
}
