using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class TurmasPage : ContentPage
{
    private readonly TurmasViewModel _viewModel;

    public TurmasPage(TurmasViewModel viewModel)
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
