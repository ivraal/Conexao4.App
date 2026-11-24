namespace Conexao4.App.Pages;

public partial class GerenciarProdutosPage : ContentPage
{
    private bool _carregouUmaVez;

    public GerenciarProdutosPage()
    {
        InitializeComponent();
    }

    // Recarrega ao voltar do formulário (cadastro ou edição)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAsync(mostrarIndicador: !_carregouUmaVez);
    }

    private async void AtualizarView_Refreshing(object? sender, EventArgs e)
    {
        await CarregarAsync(mostrarIndicador: false);
        AtualizarView.IsRefreshing = false;
    }

    // GET /api/app/produto (inclui os indisponíveis)
    private async Task CarregarAsync(bool mostrarIndicador)
    {
        CarregandoIndicator.IsRunning = mostrarIndicador;
        CarregandoIndicator.IsVisible = mostrarIndicador;

        try
        {
            var resultado = await ServiceHelper.Api.GetAsync<PagedResult<ProdutoDto>>("/api/app/produto?MaxResultCount=100");
            ListaProdutos.ItemsSource = resultado.Items
                .OrderBy(p => p.Categoria)
                .ThenBy(p => p.Nome)
                .ToList();
            _carregouUmaVez = true;
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            CarregandoIndicator.IsRunning = false;
            CarregandoIndicator.IsVisible = false;
        }
    }

    private async void CadastrarProduto_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CadastrarProdutoPage());
    }

    private async void EditarProduto_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: ProdutoDto produto })
            await Navigation.PushAsync(new CadastrarProdutoPage(produto));
    }

    // DELETE /api/app/produto/{id}
    private async void ExcluirProduto_Clicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: ProdutoDto produto })
            return;

        bool confirmar = await DisplayAlertAsync(
            "Excluir produto",
            $"Deseja realmente excluir {produto.Nome}?\n" +
            "Se quiser só tirar do cardápio por um tempo, edite e desligue \"Disponível\".",
            "Excluir",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await ServiceHelper.Api.DeleteAsync($"/api/app/produto/{produto.Id}");
            await CarregarAsync(mostrarIndicador: false);
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
    }
}
