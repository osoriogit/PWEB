using Blazored.LocalStorage;
using Microsoft.Extensions.Logging;
using RCLAPI.Services;
using RCLCompras.Services;

namespace MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Configure HttpClient for API
        builder.Services.AddScoped(sp => new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7001/")
        });

        // Add Blazored LocalStorage
        builder.Services.AddBlazoredLocalStorage();

        // Register API Services
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IProdutoService, ProdutoService>();
        builder.Services.AddScoped<ICategoriaService, CategoriaService>();
        builder.Services.AddScoped<IPaisService, PaisService>();
        builder.Services.AddScoped<ITemaService, TemaService>();
        builder.Services.AddScoped<IEncomendaService, EncomendaService>();
        builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();

        return builder.Build();
    }
}
