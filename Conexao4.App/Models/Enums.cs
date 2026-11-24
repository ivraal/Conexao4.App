namespace Conexao4.App.Models;

// Mesmos valores dos enums do back (Conexao4.Domain.Shared).
// A API manda e recebe esses campos como número.

public enum CategoriaProduto
{
    Cafes = 0,
    BebidasGeladas = 1,
    Lanches = 2,
    Doces = 3,
    Salgados = 4,
    Especiais = 5
}

public enum StatusPedido
{
    Pendente = 0,
    Confirmado = 1,
    EmPreparo = 2,
    Pronto = 3,
    Entregue = 4,
    Cancelado = 5
}

public enum FormaPagamento
{
    Pix = 0,
    Credito = 1,
    Debito = 2,
    Dinheiro = 3
}

public enum TipoPedido
{
    Retirada = 0,
    Local = 1
}

// Textos e cores pra mostrar os enums na tela
public static class EnumExtensions
{
    public static string Texto(this CategoriaProduto categoria) => categoria switch
    {
        CategoriaProduto.Cafes => "Cafés",
        CategoriaProduto.BebidasGeladas => "Bebidas geladas",
        CategoriaProduto.Lanches => "Lanches",
        CategoriaProduto.Doces => "Doces",
        CategoriaProduto.Salgados => "Salgados",
        CategoriaProduto.Especiais => "Especiais",
        _ => categoria.ToString()
    };

    public static string Texto(this StatusPedido status) => status switch
    {
        StatusPedido.Pendente => "Pendente",
        StatusPedido.Confirmado => "Confirmado",
        StatusPedido.EmPreparo => "Em preparo",
        StatusPedido.Pronto => "Pronto",
        StatusPedido.Entregue => "Entregue",
        StatusPedido.Cancelado => "Cancelado",
        _ => status.ToString()
    };

    public static string Texto(this FormaPagamento forma) => forma switch
    {
        FormaPagamento.Pix => "Pix",
        FormaPagamento.Credito => "Cartão de crédito",
        FormaPagamento.Debito => "Cartão de débito",
        FormaPagamento.Dinheiro => "Dinheiro",
        _ => forma.ToString()
    };

    public static string Texto(this TipoPedido tipo) => tipo switch
    {
        TipoPedido.Retirada => "Retirada no balcão",
        TipoPedido.Local => "Consumir no local",
        _ => tipo.ToString()
    };

    // Cores do chip de status (fundo e texto)
    public static Color CorFundo(this StatusPedido status) => status switch
    {
        StatusPedido.Pendente => Color.FromArgb("#FFF0CC"),
        StatusPedido.Confirmado => Color.FromArgb("#E8E0FF"),
        StatusPedido.EmPreparo => Color.FromArgb("#DDEBFF"),
        StatusPedido.Pronto => Color.FromArgb("#D9F2F2"),
        StatusPedido.Entregue => Color.FromArgb("#DDF5E3"),
        StatusPedido.Cancelado => Color.FromArgb("#FFE0E0"),
        _ => Color.FromArgb("#EEEEEE")
    };

    public static Color CorTexto(this StatusPedido status) => status switch
    {
        StatusPedido.Pendente => Color.FromArgb("#946200"),
        StatusPedido.Confirmado => Color.FromArgb("#5B3FA6"),
        StatusPedido.EmPreparo => Color.FromArgb("#2456A6"),
        StatusPedido.Pronto => Color.FromArgb("#1F7A7A"),
        StatusPedido.Entregue => Color.FromArgb("#267344"),
        StatusPedido.Cancelado => Color.FromArgb("#A94442"),
        _ => Color.FromArgb("#555555")
    };
}
