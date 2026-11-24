using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace Conexao4.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Uma instância só para o app todo: mesmo HttpClient e mesmo usuário logado
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<AuthService>();

        return builder.Build();
    }
}
