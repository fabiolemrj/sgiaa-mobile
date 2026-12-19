using Microsoft.Extensions.DependencyInjection;
using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class ProgramacoesPage : ContentPage
{
    private readonly ProgramacoesViewModel _viewModel;

    public ProgramacoesPage(ProgramacoesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.Itens.Count == 0)
        {
            await _viewModel.CarregarAsync();
        }
    }

    private async void OnFiltrosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new ProgramacoesFiltrosPage(_viewModel));
    }

    private async void OnSelecaoAlterada(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ProgramacaoItem item)
        {
            return;
        }

        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }

        var page = IPlatformApplication.Current!.Services.GetRequiredService<ProgramacaoDetalhesPage>();
        page.Iniciar(item);
        await Navigation.PushAsync(page);
    }
}
