
using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace Conexao4.App.Pages;

public class CategoriaImagemConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        string categoria = value?.ToString() ?? "";

        if (categoria.Contains(
            "Bebidas",
            StringComparison.OrdinalIgnoreCase))
            return "foto_bebidas.png";

        if (categoria.Contains(
            "Doces",
            StringComparison.OrdinalIgnoreCase))
            return "foto_doces.png";

        if (categoria.Contains(
            "Salgados",
            StringComparison.OrdinalIgnoreCase) ||
            categoria.Contains(
            "Lanches",
            StringComparison.OrdinalIgnoreCase))
            return "foto_salgados.png";

        return "foto_cafes.png";
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
