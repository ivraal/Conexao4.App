namespace Conexao4.App.Pages;

public partial class DetalheProdutoPage : ContentPage
{
    private readonly ProdutoDto _produto;
    private int _quantidade = 1;

    // Recebe o produto que já veio na lista do cardápio
    public DetalheProdutoPage(ProdutoDto produto)
    {
        InitializeComponent();

        _produto = produto;
        BindingContext = produto;

        NomeLabel.Text = produto.Nome;
        CategoriaLabel.Text = produto.CategoriaTexto;
        PrecoLabel.Text = produto.PrecoFormatado;
        DescricaoLabel.Text = string.IsNullOrWhiteSpace(produto.Descricao)
            ? "Produto especial da Conexão 4 Café."
            : produto.Descricao;

        IndisponivelLabel.IsVisible = !produto.Disponivel;
        AdicionarButton.IsEnabled = produto.Disponivel;

        AtualizarTotal();
    }

    private void AtualizarTotal()
    {
        QuantidadeLabel.Text = _quantidade.ToString();
        TotalLabel.Text = $"Total: {Formato.Dinheiro(_produto.Preco * _quantidade)}";
        AdicionarButton.Text = $"Adicionar ao carrinho – {Formato.Dinheiro(_produto.Preco * _quantidade)}";
    }

    private void Aumentar_Clicked(object? sender, EventArgs e)
    {
        if (_quantidade < 99)
        {
            _quantidade++;
            AtualizarTotal();
        }
    }

    private void Diminuir_Clicked(object? sender, EventArgs e)
    {
        if (_quantidade > 1)
        {
            _quantidade--;
            AtualizarTotal();
        }
    }

    private async void AdicionarCarrinho_Clicked(object? sender, EventArgs e)
    {
        AdicionarButton.IsEnabled = false;
        try
        {
            await CarrinhoHelper.AdicionarAsync(_produto, _quantidade);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            AdicionarButton.IsEnabled = true;
            await ServiceHelper.MostrarErroAsync(ex);
        }
    }
}
