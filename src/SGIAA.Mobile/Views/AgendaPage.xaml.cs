using Microsoft.Extensions.DependencyInjection;
using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class AgendaPage : ContentPage
{
    private readonly AgendaViewModel _viewModel;

    public AgendaPage(AgendaViewModel viewModel)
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

    private void OnDiaSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not CalendarioDiaCelula celula)
        {
            return;
        }

        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }

        _viewModel.SelecionarDia(celula);
    }

    private async void OnEventoSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not AgendaEventoItem evento)
        {
            return;
        }

        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }

        var page = IPlatformApplication.Current!.Services.GetRequiredService<AgendaEventoPage>();
        page.Iniciar(evento.Item);
        await Navigation.PushAsync(page);
    }

    private async void OnFiltrosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AgendaFiltrosPage(_viewModel));
    }
}
