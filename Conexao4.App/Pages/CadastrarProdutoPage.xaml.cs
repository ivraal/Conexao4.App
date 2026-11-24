using System.Globalization;

namespace Conexao4.App.Pages;

public partial class CadastrarProdutoPage : ContentPage
{
    private static readonly CategoriaProduto[] Categorias = Enum.GetValues<CategoriaProduto>();

    // null = cadastro novo; preenchido = edição
    private readonly ProdutoDto? _produtoEdicao;
    private bool _salvando;

    public CadastrarProdutoPage(ProdutoDto? produto = null)
    {
        InitializeComponent();

        CategoriaPicker.ItemsSource = Categorias.Select(c => c.Texto()).ToList();

        _produtoEdicao = produto;
        if (produto == null)
            return;

        Title = "Editar Produto";
        TituloFormularioLabel.Text = "Editar Produto";
        SubtituloFormularioLabel.Text = "Atualize as informações do produto selecionado.";

        NomeEntry.Text = produto.Nome;
        // Com ponto: o teclado numérico do Android nem sempre deixa digitar vírgula.
        // Na hora de salvar, aceita os dois.
        PrecoEntry.Text = produto.Preco.ToString("F2", CultureInfo.InvariantCulture);
        CategoriaPicker.SelectedIndex = Array.IndexOf(Categorias, produto.Categoria);
        DescricaoEditor.Text = produto.Descricao;
        UrlImagemEntry.Text = produto.UrlImagem;
        DisponivelSwitch.IsToggled = produto.Disponivel;
    }

    private async void SalvarProduto_Clicked(object? sender, EventArgs e)
    {
        if (_salvando)
            return;

        string nome = NomeEntry.Text?.Trim() ?? "";
        string url = UrlImagemEntry.Text?.Trim() ?? "";

        if (nome.Length == 0)
        {
            await DisplayAlertAsync("Atenção", "Informe o nome do produto.", "OK");
            return;
        }

        if (CategoriaPicker.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione uma categoria.", "OK");
            return;
        }

        // Aceita "14,90" e "14.90"
        string precoTexto = (PrecoEntry.Text ?? "").Trim().Replace('.', ',');
        if (!decimal.TryParse(precoTexto, NumberStyles.Number, Formato.PtBr, out decimal preco) || preco <= 0)
        {
            await DisplayAlertAsync("Atenção", "Informe um preço válido. Exemplo: 14,90", "OK");
            return;
        }

        if (url.Length > 0 && !Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            await DisplayAlertAsync("Atenção", "A URL da imagem não é válida.", "OK");
            return;
        }

        var dados = new SalvarProdutoDto
        {
            Nome = nome,
            Descricao = string.IsNullOrWhiteSpace(DescricaoEditor.Text) ? null : DescricaoEditor.Text.Trim(),
            Preco = preco,
            UrlImagem = url.Length == 0 ? null : url,
            Categoria = Categorias[CategoriaPicker.SelectedIndex],
            Disponivel = DisponivelSwitch.IsToggled
        };

        _salvando = true;
        SalvarButton.IsEnabled = false;
        SalvarButton.Text = "Salvando...";

        try
        {
            if (_produtoEdicao == null)
                await ServiceHelper.Api.PostAsync<ProdutoDto>("/api/app/produto", dados);           // POST: cria
            else
                await ServiceHelper.Api.PutAsync<ProdutoDto>($"/api/app/produto/{_produtoEdicao.Id}", dados); // PUT: atualiza

            await DisplayAlertAsync(
                _produtoEdicao == null ? "Produto cadastrado" : "Produto atualizado",
                $"{nome} foi salvo com sucesso!",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await ServiceHelper.MostrarErroAsync(ex);
        }
        finally
        {
            _salvando = false;
            SalvarButton.IsEnabled = true;
            SalvarButton.Text = "Salvar Produto";
        }
    }

    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
