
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
