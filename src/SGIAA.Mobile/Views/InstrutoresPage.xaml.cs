using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class InstrutoresPage : ContentPage
{
    private readonly InstrutoresViewModel _viewModel;

    public InstrutoresPage(InstrutoresViewModel viewModel)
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
}
