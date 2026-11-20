
using System;
using System.Collections.Generic;
using Microsoft.Maui.Graphics;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class MeusPedidosPage : ContentPage
{
    public MeusPedidosPage()
    {
        InitializeComponent();

        ListaPedidos.ItemsSource = PedidoService.ObterPedidos();
    }

    private async void VerDetalhes_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button botao &&
            botao.CommandParameter is PedidoSimulado pedido)
        {
            await DisplayAlertAsync(
                $"Pedido #{pedido.Numero}",
                $"Status: {pedido.Status}\n" +
                $"Total: {pedido.TotalFormatado}",
                "OK");
        }
    }
}

public class PedidoSimulado
{
    public string Numero { get; set; } = "";

    public DateTime Data { get; set; }

    public decimal Total { get; set; }

    public string Status { get; set; } = "";

    public string NumeroFormatado => $"Pedido #{Numero}";

    public string DataFormatada =>
        Data.ToString("dd/MM/yyyy 'às' HH:mm");

    public string TotalFormatado =>
        $"Total: R$ {Total:N2}";

    public Color CorFundoStatus => Status switch
    {
        "Pendente" => Color.FromArgb("#FFF0CC"),
        "Em preparo" => Color.FromArgb("#DDEBFF"),
        "Concluído" => Color.FromArgb("#DDF5E3"),
        "Cancelado" => Color.FromArgb("#FFE0E0"),
        _ => Color.FromArgb("#EEEEEE")
    };

    public Color CorTextoStatus => Status switch
    {
        "Pendente" => Color.FromArgb("#946200"),
        "Em preparo" => Color.FromArgb("#2456A6"),
        "Concluído" => Color.FromArgb("#267344"),
        "Cancelado" => Color.FromArgb("#A94442"),
        _ => Color.FromArgb("#555555")
    };
}
