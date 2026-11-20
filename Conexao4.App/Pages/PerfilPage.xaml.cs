
using System;

namespace Conexao4.App.Pages;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    private async void Sair_Clicked(
        object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Sair da conta",
            "Deseja retornar à tela de login?",
            "Sair",
            "Cancelar");

        if (!confirmar)
            return;

        await Shell.Current.GoToAsync("//login");
    }
}
