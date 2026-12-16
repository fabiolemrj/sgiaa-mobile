using Microsoft.Extensions.DependencyInjection;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class AgendaEventoPage : ContentPage
{
    private readonly AgendaEventoViewModel _viewModel;

    public AgendaEventoPage(AgendaEventoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void Iniciar(AgendaItem item) => _viewModel.Iniciar(item);

    private async void OnVerProgramacaoClicked(object? sender, EventArgs e)
    {
        var item = await _viewModel.PrepararProgramacaoAsync();
        if (item is null)
        {
            return;
        }

        var page = IPlatformApplication.Current!.Services.GetRequiredService<ProgramacaoDetalhesPage>();
        page.Iniciar(item);
        await Navigation.PushAsync(page);
    }
}
