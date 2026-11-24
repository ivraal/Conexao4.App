using System.Globalization;

namespace Conexao4.App.Models;

// Classes que espelham o JSON da API (ver docs/API.md do repositório do TCC).
// O JSON vem em camelCase e o ApiService converte para estas propriedades.

public static class Formato
{
    public static readonly CultureInfo PtBr = new("pt-BR");

    public static string Dinheiro(decimal valor) => valor.ToString("C", PtBr);
}

public class ProdutoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public string? UrlImagem { get; set; }
    public CategoriaProduto Categoria { get; set; }
    public bool Disponivel { get; set; } = true;

    // Usados nas telas
    public string PrecoFormatado => Formato.Dinheiro(Preco);
    public string CategoriaTexto => Categoria.Texto();
}

// Corpo do POST/PUT de produto (admin)
public class SalvarProdutoDto
{
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public string? UrlImagem { get; set; }
    public CategoriaProduto Categoria { get; set; }
    public bool Disponivel { get; set; } = true;
}

// Item do carrinho (pedidoId nulo) ou de um pedido já feito
public class ItemPedidoDto
{
    public int Id { get; set; }
    public int? PedidoId { get; set; }
    public int ProdutoId { get; set; }
    public ProdutoDto? Produto { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }

    public string NomeProduto => Produto?.Nome ?? $"Produto #{ProdutoId}";
    public string PrecoUnitarioFormatado => Formato.Dinheiro(PrecoUnitario);
    public string SubtotalFormatado => Formato.Dinheiro(Subtotal);
}

public class PedidoDto
{
    public int Id { get; set; }
    public string? NomeCliente { get; set; }
    public StatusPedido Status { get; set; }
    public decimal Total { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public TipoPedido TipoPedido { get; set; }
    public string? Observacao { get; set; }
    public DateTime CreationTime { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();

    public string NumeroTexto => $"Pedido #{Id}";
    public string DataTexto => CreationTime.ToString("dd/MM/yyyy 'às' HH:mm", Formato.PtBr);
    public string TotalFormatado => Formato.Dinheiro(Total);
    public int QuantidadeItens => Itens.Sum(i => i.Quantidade);
    public string StatusTexto => Status.Texto();
    public Color CorFundoStatus => Status.CorFundo();
    public Color CorTextoStatus => Status.CorTexto();

    // Usados na tela do admin (Gerenciar Pedidos)
    public string ClienteTexto => string.IsNullOrWhiteSpace(NomeCliente) ? "Cliente" : NomeCliente!;
    public bool Encerrado => Status is StatusPedido.Entregue or StatusPedido.Cancelado;
    public bool PodeAvancar => !Encerrado;
    public bool PodeCancelar => !Encerrado;

    // Próxima etapa: Pendente → Confirmado → Em preparo → Pronto → Entregue
    public StatusPedido ProximoStatus => Status switch
    {
        StatusPedido.Pendente => StatusPedido.Confirmado,
        StatusPedido.Confirmado => StatusPedido.EmPreparo,
        StatusPedido.EmPreparo => StatusPedido.Pronto,
        _ => StatusPedido.Entregue
    };

    public string TextoAvancar => ProximoStatus switch
    {
        StatusPedido.Confirmado => "Confirmar",
        StatusPedido.EmPreparo => "Iniciar preparo",
        StatusPedido.Pronto => "Marcar pronto",
        _ => "Marcar entregue"
    };
}

// Corpo do POST finalizar-carrinho
public class FinalizarCarrinhoInput
{
    public FormaPagamento FormaPagamento { get; set; }
    public TipoPedido TipoPedido { get; set; }
    public string? Observacao { get; set; }
}

public class DashboardDto
{
    public decimal VendasHoje { get; set; }
    public int PedidosHoje { get; set; }
    public decimal TicketMedio { get; set; }
    public int PedidosPendentes { get; set; }
    public List<TopProdutoDto> TopProdutos { get; set; } = new();
}

public class TopProdutoDto
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal Receita { get; set; }

    public string ReceitaFormatada => Formato.Dinheiro(Receita);
}

// Formatos de lista do ABP: { items } e { totalCount, items }
public class ListResult<T>
{
    public List<T> Items { get; set; } = new();
}

public class PagedResult<T> : ListResult<T>
{
    public long TotalCount { get; set; }
}

// Usuário logado (vem de /api/abp/application-configuration)
public class UsuarioAtual
{
    public string? UserName { get; set; }
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public bool IsAdmin { get; set; }

    public string NomeExibicao =>
        !string.IsNullOrWhiteSpace(Nome) ? Nome! :
        !string.IsNullOrWhiteSpace(UserName) ? UserName! :
        Email ?? "";
}
