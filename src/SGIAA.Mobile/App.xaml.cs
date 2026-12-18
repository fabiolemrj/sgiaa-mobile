using Microsoft.Extensions.DependencyInjection;
using SGIAA.Mobile.Services;
using SGIAA.Mobile.Views;

namespace SGIAA.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var services = IPlatformApplication.Current!.Services;
        var apiClient = services.GetRequiredService<ApiClient>();
        apiClient.SessaoExpirada += () => MainThread.BeginInvokeOnMainThread(MostrarLogin);

        return new Window(services.GetRequiredService<LoginPage>());
    }

    public static void MostrarLogin()
    {
        var services = IPlatformApplication.Current!.Services;
        if (Current?.Windows is { Count: > 0 } windows)
        {
            windows[0].Page = services.GetRequiredService<LoginPage>();
        }
    }

    public static void MostrarApp()
    {
        var services = IPlatformApplication.Current!.Services;
        if (Current?.Windows is { Count: > 0 } windows)
        {
            windows[0].Page = services.GetRequiredService<AppShell>();
        }
    }
}