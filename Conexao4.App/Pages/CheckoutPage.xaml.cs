
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Conexao4.App.Models;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class CheckoutPage : ContentPage
{
    private readonly List<Produto> _produtos;

    private string _pagamento = "Pix";
    private string _modalidade = "Retirada";

    public CheckoutPage(List<Produto> produtos)
    {
        InitializeComponent();

        _produtos = produtos;

        AtualizarResumo();
    }

    private void AtualizarResumo()
    {
        var itens = _produtos
            .GroupBy(p => p.Nome)
            .Select(grupo =>
                $"{grupo.Count()}x {grupo.Key}")
            .ToList();

        ResumoLabel.Text = string.Join("\n", itens);

        decimal total = _produtos.Sum(p => p.Preco);

        TotalLabel.Text = "Total: " +
            total.ToString("C", new CultureInfo("pt-BR"));
    }

    private void Pagamento_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton radio)
        {
            _pagamento = radio.Value?.ToString() ?? "Pix";
        }
    }

    private void Modalidade_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton radio)
        {
            _modalidade = radio.Value?.ToString() ?? "Retirada";
        }
    }

    private async void Confirmar_Clicked(
        object? sender, EventArgs e)
    {
        // Verificar se existem produtos
        if (_produtos.Count == 0)
        {
            await DisplayAlertAsync(
                "Carrinho vazio",
                "Adicione produtos antes de confirmar.",
                "OK");

            return;
        }

        // Capturar observações
        string observacoes =
            ObservacoesEditor.Text?.Trim() ?? "";

        // Montar mensagem de confirmação
        string mensagem =
            $"Pagamento: {_pagamento}\n" +
            $"Modalidade: {_modalidade}\n" +
            $"Observações: {(string.IsNullOrWhiteSpace(observacoes) ? "Nenhuma" : observacoes)}";

        // Solicitar confirmação
        bool confirmar = await DisplayAlertAsync(
            "Confirmar pedido",
            mensagem,
            "Confirmar",
            "Voltar");

        if (!confirmar)
            return;

        // Calcular o valor antes de limpar o carrinho
        decimal total = _produtos.Sum(p => p.Preco);

        // Registrar o pedido no serviço
        var pedido = PedidoService.AdicionarPedido(total);

        // Obter o número gerado automaticamente
        string numeroPedido = pedido.Numero;

        // Abrir a tela de pedido confirmado
        await Navigation.PushAsync(
            new PedidoConfirmadoPage(
                numeroPedido,
                _pagamento,
                _modalidade,
                total));

        // Limpar o carrinho após abrir a confirmação
        _produtos.Clear();
    }
}
