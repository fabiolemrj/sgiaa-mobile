using Microsoft.Maui.Storage;

namespace SGIAA.Mobile.Views;

public partial class LicencaPage : ContentPage
{
    public LicencaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!string.IsNullOrWhiteSpace(LicencaLabel.Text))
        {
            return;
        }

        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("license-agpl-3.0.txt");
            using var reader = new StreamReader(stream);
            LicencaLabel.Text = await reader.ReadToEndAsync();
        }
        catch (Exception)
        {
            LicencaLabel.Text = "Não foi possível carregar o texto da licença.";
        }
        finally
        {
            Carregando.IsRunning = false;
            Carregando.IsVisible = false;
        }
    }
}
