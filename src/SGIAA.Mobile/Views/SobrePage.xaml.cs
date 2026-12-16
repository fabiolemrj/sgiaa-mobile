using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;
using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class SobrePage : ContentPage
{
    private readonly SobreViewModel _viewModel;

    public SobrePage(SobreViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarAsync();
    }

    private async void OnVerLicencaClicked(object? sender, EventArgs e)
    {
        var page = IPlatformApplication.Current!.Services.GetRequiredService<LicencaPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnVoltarInicioClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//inicio");
    }

    private async void OnAbrirLicencaUrlClicked(object? sender, EventArgs e)
        => await AbrirUrlAsync(_viewModel.LicencaUrl);

    private async void OnAbrirRepositorioClicked(object? sender, EventArgs e)
        => await AbrirUrlAsync(_viewModel.RepositorioUrl);

    private static async Task AbrirUrlAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(uri);
        }
        catch (Exception)
        {
            // Sem aplicativo disponível para abrir o link.
        }
    }
}
