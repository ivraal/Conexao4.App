
using System;

namespace Conexao4.App.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void AbrirCardapio_Clicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//cliente/cardapio");
    }
}
