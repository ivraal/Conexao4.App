
using System;
using System.Collections.Generic;
using System.Globalization;
using Conexao4.App.Models;

namespace Conexao4.App.Pages;

public partial class DetalheProdutoPage : ContentPage
{
    private readonly Produto _produto;
    private readonly List<Produto> _carrinho;
    private int _quantidade = 1;

    public DetalheProdutoPage(
        Produto produto,
        List<Produto> carrinho)
    {
        InitializeComponent();
        BindingContext = produto;

        _produto = produto;
        _carrinho = carrinho;

        NomeLabel.Text = produto.Nome;
        CategoriaLabel.Text = produto.Categoria;
        PrecoLabel.Text = FormatarPreco(produto.Preco);

        // Descrição temporária até confirmarmos
        // se o modelo Produto possui essa propriedade.
        DescricaoLabel.Text =
    string.IsNullOrWhiteSpace(produto.Descricao)
        ? "Produto especial da Conexão 4 Café."
        : produto.Descricao;

        AtualizarTotal();
    }

    private static string FormatarPreco(decimal valor)
    {
        return valor.ToString(
            "C",
            new CultureInfo("pt-BR"));
    }

    private void AtualizarTotal()
    {
        QuantidadeLabel.Text = _quantidade.ToString();

        decimal total = _produto.Preco * _quantidade;

        TotalLabel.Text = $"Total: {FormatarPreco(total)}";
    }

    private void Aumentar_Clicked(object? sender, EventArgs e)
    {
        _quantidade++;
        AtualizarTotal();
    }

    private void Diminuir_Clicked(object? sender, EventArgs e)
    {
        if (_quantidade > 1)
        {
            _quantidade--;
            AtualizarTotal();
        }
    }

    private async void AdicionarCarrinho_Clicked(
        object? sender,
        EventArgs e)
    {
        for (int i = 0; i < _quantidade; i++)
        {
            _carrinho.Add(_produto);
        }

        await DisplayAlertAsync(
            "Carrinho",
            $"{_quantidade} unidade(s) de {_produto.Nome} adicionada(s)!",
            "OK");

        await Navigation.PopAsync();
    }
}
