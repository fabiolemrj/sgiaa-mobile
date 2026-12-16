using Microsoft.Extensions.Logging;
using SGIAA.Mobile.Services;
using SGIAA.Mobile.ViewModels;
using SGIAA.Mobile.Views;

namespace SGIAA.Mobile;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Infraestrutura HTTP / sessão
        builder.Services.AddSingleton(_ => new HttpClient
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        });
        builder.Services.AddSingleton<SessaoStore>();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<AgendaApiService>();
        builder.Services.AddSingleton<CadastrosApiService>();
        builder.Services.AddSingleton<SistemaApiService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<AgendaViewModel>();
        builder.Services.AddTransient<AgendaEventoViewModel>();
        builder.Services.AddTransient<ProgramacoesViewModel>();
        builder.Services.AddTransient<ProgramacaoDetalhesViewModel>();
        builder.Services.AddTransient<InstrutoresViewModel>();
        builder.Services.AddTransient<TurmasViewModel>();
        builder.Services.AddTransient<SobreViewModel>();

        // Páginas
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<AgendaPage>();
        builder.Services.AddTransient<AgendaEventoPage>();
        builder.Services.AddTransient<ProgramacoesPage>();
        builder.Services.AddTransient<ProgramacaoDetalhesPage>();
        builder.Services.AddTransient<InstrutoresPage>();
        builder.Services.AddTransient<TurmasPage>();
        builder.Services.AddTransient<SobrePage>();
        builder.Services.AddTransient<LicencaPage>();
        builder.Services.AddTransient<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
