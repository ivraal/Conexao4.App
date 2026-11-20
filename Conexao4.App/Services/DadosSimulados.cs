
using System.Collections.Generic;
using Conexao4.App.Models;

namespace Conexao4.App.Services;

public static class DadosSimulados
{
    private static readonly List<Produto> _produtos = new()
    {
        new Produto
        {
            Nome = "Cappuccino Italiano",
            Preco = 14.90m,
            Categoria = "Cafés",
            Descricao = "Café espresso com leite vaporizado."
        },
        new Produto
        {
            Nome = "Café Coado Especial",
            Preco = 9.90m,
            Categoria = "Cafés"
        },
        new Produto
        {
            Nome = "Iced Latte",
            Preco = 16.90m,
            Categoria = "Bebidas geladas"
        },
        new Produto
        {
            Nome = "Frappuccino Caramelo",
            Preco = 22.90m,
            Categoria = "Bebidas geladas"
        },
        new Produto
        {
            Nome = "Cold Brew 12h",
            Preco = 18.90m,
            Categoria = "Bebidas geladas"
        },
        new Produto
        {
            Nome = "Croissant de Presunto e Queijo",
            Preco = 19.90m,
            Categoria = "Lanches"
        },
        new Produto
        {
            Nome = "Sanduíche Caprese",
            Preco = 24.90m,
            Categoria = "Lanches"
        },
        new Produto
        {
            Nome = "Brownie de Chocolate",
            Preco = 14.90m,
            Categoria = "Doces"
        },
        new Produto
        {
            Nome = "Tiramisù",
            Preco = 22.90m,
            Categoria = "Doces"
        },
        new Produto
        {
            Nome = "Quiche Lorraine",
            Preco = 16.90m,
            Categoria = "Salgados"
        },
        new Produto
        {
            Nome = "Coxinha",
            Preco = 8.90m,
            Categoria = "Salgados"
        },
        new Produto
        {
            Nome = "Chocolate Quente da Casa",
            Preco = 15.90m,
            Categoria = "Especiais"
        }
    };

    public static List<Produto> ObterProdutos()
    {
        return _produtos;
    }
}
