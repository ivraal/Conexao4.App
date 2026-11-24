
using System;
using System.Collections.Generic;
using System.Linq;
using Conexao4.App.Pages;

namespace Conexao4.App.Services;

public static class PedidoService
{
    // Pedidos registrados durante a execução do aplicativo
    private static readonly List<PedidoSimulado> _pedidos = new();

    private static int _proximoNumero = 1;

    // Retorna todos os pedidos, do mais recente para o mais antigo
    public static List<PedidoSimulado> ObterPedidos()
    {
        return _pedidos
            .OrderByDescending(p => p.Data)
            .ToList();
    }

    // Registra um novo pedido
    public static PedidoSimulado AdicionarPedido(decimal total)
    {
        var pedido = new PedidoSimulado
        {
            Numero = _proximoNumero.ToString("D4"),
            Data = DateTime.Now,
            Total = total,
            Status = "Pendente"
        };

        _proximoNumero++;

        _pedidos.Add(pedido);

        return pedido;
    }

    // Atualiza o status de um pedido
    public static bool AtualizarStatus(string numero, string novoStatus)
    {
        var pedido = _pedidos.FirstOrDefault(p => p.Numero == numero);

        if (pedido == null)
            return false;

        pedido.Status = novoStatus;

        return true;
    }
}

// Dados simulados usados só pelas telas do admin; saem quando o admin for ligado na API.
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
