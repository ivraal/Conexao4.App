namespace Conexao4.App.Pages;

public partial class CardapioPage : ContentPage
{
    // Produtos vindos da API. A busca e o filtro de categoria são feitos aqui no app,
    // em cima desta lista, sem precisar chamar a API de novo.
    private List<ProdutoDto> _produtos = new();

    // "Todos" ou o nome de um CategoriaProduto (ex.: "Cafes")
    private string _categoriaSelecionada = "Todos";

    public CardapioPage()
    {
        InitializeComponent();
        AtualizarBotoesCategorias();
    }

    // Recarrega toda vez que a aba aparece (pega produtos novos ou que ficaram indisponíveis)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarProdutosAsync(mostrarIndicador: _produtos.Count == 0);
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarProdutosAsync(mostrarIndicador: false);
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/produto (rota pública)
    private async Task CarregarProdutosAsync(bool mostrarIndicador)
    {
        CarregandoIndicator.IsRunning = mostrarIndicador;
        CarregandoIndicator.IsVisible = mostrarIndicador;

        try
        {
            var resultado = await ServiceHelper.Api.GetAsync<PagedResult<ProdutoDto>>(
                "/api/app/produto?MaxResultCount=100");

            // Disponíveis primeiro, depois por categoria e nome
            _produtos = resultado.Items
                .OrderByDescending(p => p.Disponivel)
                .ThenBy(p => p.Categoria)
                .ThenBy(p => p.Nome)
                .ToList();

            VazioLabel.Text = "Nenhum produto encontrado.";
        }
        catch (Exception ex)
        {
            VazioLabel.Text = "Não foi possível carregar o cardápio.\nPuxe para baixo para tentar de novo.";
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            CarregandoIndicator.IsRunning = false;
            CarregandoIndicator.IsVisible = false;
        }

        AtualizarCardapio();
    }

    private void AtualizarCardapio()
    {
        string busca = PesquisaBar.Text?.Trim() ?? "";

        var produtos = _produtos
            .Where(produto =>
                _categoriaSelecionada == "Todos" ||
                produto.Categoria.ToString() == _categoriaSelecionada)
            .Where(produto =>
                string.IsNullOrWhiteSpace(busca) ||
                produto.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                (produto.Descricao?.Contains(busca, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        ListaProdutos.ItemsSource = produtos;
        ContadorLabel.Text = $"{produtos.Count} produto(s) encontrado(s)";
    }

    private void PesquisaBar_TextChanged(object? sender, TextChangedEventArgs e)
    {
        AtualizarCardapio();
    }

    private void Categoria_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button botao)
        {
            _categoriaSelecionada = botao.CommandParameter?.ToString() ?? "Todos";
            AtualizarBotoesCategorias();
            AtualizarCardapio();
        }
    }

    private void AtualizarBotoesCategorias()
    {
        Button[] botoes = { BtnTodos, BtnCafes, BtnBebidas, BtnDoces, BtnSalgados, BtnLanches, BtnEspeciais };

        foreach (Button botao in botoes)
        {
            bool selecionado = botao.CommandParameter?.ToString() == _categoriaSelecionada;

            botao.BackgroundColor = Color.FromArgb(selecionado ? "#E87508" : "#FFFFFF");
            botao.TextColor = Color.FromArgb(selecionado ? "#FFFFFF" : "#74452B");
            botao.BorderColor = Color.FromArgb("#D8A064");
            botao.BorderWidth = 1;
        }
    }

    private async void AbrirCarrinho_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cliente/carrinho/carrinhopagina");
    }

    // Tocar no card abre o detalhe do produto
    private async void Produto_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: ProdutoDto produto })
            await Navigation.PushAsync(new DetalheProdutoPage(produto));
    }

    // Botão "Adicionar" do card: coloca 1 unidade direto no carrinho
    private async void AdicionarCarrinho_Clicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: ProdutoDto produto } botao)
            return;

        botao.IsEnabled = false;
        try
        {
            await CarrinhoHelper.AdicionarAsync(produto, 1);
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            botao.IsEnabled = true;
        }
    }
}
