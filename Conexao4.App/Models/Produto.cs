
namespace Conexao4.App.Models;

public class Produto
{
    public string Nome { get; set; } = "";

    public string Descricao { get; set; } = "";

    public decimal Preco { get; set; }

    public string Categoria { get; set; } = "";

    public string UrlImagem { get; set; } = "";

    public bool Disponivel { get; set; } = true;
}
