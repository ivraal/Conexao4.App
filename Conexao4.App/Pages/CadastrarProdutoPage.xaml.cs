
using System;
using System.Globalization;
using Conexao4.App.Models;
using Conexao4.App.Services;

namespace Conexao4.App.Pages;

public partial class CadastrarProdutoPage : ContentPage
{
    private readonly Produto? _produtoEdicao;

    public CadastrarProdutoPage(Produto? produto = null)
    {
        InitializeComponent();

        _produtoEdicao = produto;

        // Se recebeu um produto, estamos editando
        if (_produtoEdicao != null)
        {
            Title = "Editar Produto";

            TituloFormularioLabel.Text = "Editar Produto";

            SubtituloFormularioLabel.Text =
                "Atualize as informações do produto selecionado.";

            NomeEntry.Text = _produtoEdicao.Nome;

            PrecoEntry.Text = _produtoEdicao.Preco.ToString(
                "F2",
                new CultureInfo("pt-BR"));

            CategoriaPicker.SelectedItem =
                _produtoEdicao.Categoria;

            DescricaoEditor.Text =
                _produtoEdicao.Descricao;
        }
    }

    private async void SalvarProduto_Clicked(
        object? sender, EventArgs e)
    {
        // Validar nome
        if (string.IsNullOrWhiteSpace(NomeEntry.Text))
        {
            await DisplayAlertAsync(
                "Atenção",
                "Informe o nome do produto.",
                "OK");
            return;
        }

        // Validar categoria
        if (CategoriaPicker.SelectedIndex == -1)
        {
            await DisplayAlertAsync(
                "Atenção",
                "Selecione uma categoria.",
                "OK");
            return;
        }

        // Validar preço
        bool precoValido = decimal.TryParse(
            PrecoEntry.Text,
            NumberStyles.Number,
            new CultureInfo("pt-BR"),
            out decimal preco);

        if (!precoValido || preco <= 0)
        {
            await DisplayAlertAsync(
                "Atenção",
                "Informe um preço válido. Exemplo: 14,90",
                "OK");
            return;
        }

        // Capturar informações
        string nome = NomeEntry.Text.Trim();

        string categoria =
            CategoriaPicker.SelectedItem?.ToString() ?? "";

        string descricao =
            DescricaoEditor.Text?.Trim() ?? "";

        // Editar produto existente
        if (_produtoEdicao != null)
        {
            _produtoEdicao.Nome = nome;
            _produtoEdicao.Categoria = categoria;
            _produtoEdicao.Preco = preco;
            _produtoEdicao.Descricao = descricao;

            await DisplayAlertAsync(
                "Produto atualizado",
                $"{nome} foi atualizado com sucesso!",
                "OK");
        }
        else
        {
            // Cadastrar novo produto
            Produto novoProduto = new Produto
            {
                Nome = nome,
                Categoria = categoria,
                Preco = preco,
                Descricao = descricao
            };

            DadosSimulados.ObterProdutos().Add(novoProduto);

            await DisplayAlertAsync(
                "Produto cadastrado",
                $"{nome} foi adicionado com sucesso!",
                "OK");
        }

        // Retornar à tela anterior
        await Navigation.PopAsync();
    }

    private async void Cancelar_Clicked(
        object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
