using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Conexao4.App.Services;

// Usado pelo Cardápio e pelo Detalhe do produto
public static class CarrinhoHelper
{
    // POST /api/app/item-pedido/adicionar-ao-carrinho/{produtoId}?quantidade=N
    // O carrinho fica salvo no back, ligado ao usuário logado.
    // Se o produto já estiver no carrinho, o back soma a quantidade.
    public static async Task AdicionarAsync(ProdutoDto produto, int quantidade)
    {
        await ServiceHelper.Api.PostAsync<ItemPedidoDto>(
            $"/api/app/item-pedido/adicionar-ao-carrinho/{produto.Id}?quantidade={quantidade}");

        var snackbar = Snackbar.Make(
            $"{quantidade}x {produto.Nome} adicionado ao carrinho",
            async () => await Shell.Current.GoToAsync("//cliente/carrinho/carrinhopagina"),
            "VER CARRINHO",
            TimeSpan.FromSeconds(4),
            new SnackbarOptions
            {
                BackgroundColor = Color.FromArgb("#241109"),
                TextColor = Colors.White,
                ActionButtonTextColor = Color.FromArgb("#E87508"),
                CornerRadius = 12
            });

        await snackbar.Show();
    }
}
