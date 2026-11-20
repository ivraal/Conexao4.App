
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Conexao4.App.Models;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class CarrinhoPage : ContentPage
{

    private readonly List<Produto> _produtos;

    // Construtor utilizado pela aba Carrinho
    public CarrinhoPage() : this(CarrinhoService.Produtos)
    {
    }

    // Construtor original, mantido
    public CarrinhoPage(List<Produto> produtos)
    {
        InitializeComponent();
        _produtos = produtos;
        AtualizarCarrinho();
    }

    // Atualiza os produtos sempre que entrar na tela
    protected override void OnAppearing()
    {
        base.OnAppearing();
        AtualizarCarrinho();
    }
    

    private void AtualizarCarrinho()
    {
        var itens = _produtos
            .GroupBy(p => p.Nome)
.Select(grupo => new
{
    Nome = grupo.Key,
    Categoria = grupo.First().Categoria,
    Preco = grupo.First().Preco,
    Quantidade = grupo.Count(),
    Subtotal = grupo.Sum(p => p.Preco),
                PrecoFormatado = grupo.First().Preco.ToString(
                    "C", new CultureInfo("pt-BR")),
                SubtotalFormatado = grupo.Sum(p => p.Preco).ToString(
                    "C", new CultureInfo("pt-BR"))
            })
            .ToList();

        ListaCarrinho.ItemsSource = null;
        ListaCarrinho.ItemsSource = itens;

        decimal total = _produtos.Sum(p => p.Preco);

        TotalLabel.Text = $"Total: {total.ToString(
            "C", new CultureInfo("pt-BR"))}";
    }

    private void Aumentar_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is string nome)
        {
            var produto = _produtos.FirstOrDefault(
                p => p.Nome == nome);

            if (produto != null)
            {
                _produtos.Add(produto);
                AtualizarCarrinho();
            }
        }
    }

    private void Diminuir_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is string nome)
        {
            var produto = _produtos.FirstOrDefault(
                p => p.Nome == nome);

            if (produto != null)
            {
                _produtos.Remove(produto);
                AtualizarCarrinho();
            }
        }
    }

    private void Remover_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is string nome)
        {
            _produtos.RemoveAll(p => p.Nome == nome);
            AtualizarCarrinho();
        }
    }

    private async void Esvaziar_Clicked(object? sender, EventArgs e)
    {
        if (_produtos.Count == 0)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Esvaziar carrinho",
            "Deseja remover todos os produtos?",
            "Sim",
            "Não");

        if (confirmar)
        {
            _produtos.Clear();
            AtualizarCarrinho();
        }
    }


    private async void Finalizar_Clicked(
        object? sender, EventArgs e)
    {
        if (_produtos.Count == 0)
        {
            await DisplayAlertAsync(
                "Carrinho vazio",
                "Adicione produtos antes de finalizar.",
                "OK");
            return;
        }

        await Navigation.PushAsync(
            new CheckoutPage(_produtos));
    }

}
