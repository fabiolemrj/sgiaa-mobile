using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class InstrutoresFiltrosPage : ContentPage
{
    private readonly InstrutoresViewModel _viewModel;

    public InstrutoresFiltrosPage(InstrutoresViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;

        BuscaEntry.Text = viewModel.Busca;
        ConfigurarPicker(SituacaoPicker, viewModel.OpcoesSituacao, viewModel.SituacaoId);
        ConfigurarPicker(DisciplinaPicker, viewModel.OpcoesDisciplinas, viewModel.DisciplinaId);
    }

    private static void ConfigurarPicker(Picker picker, IReadOnlyList<OpcaoFiltro> opcoes, int? idSelecionado)
    {
        var lista = opcoes.ToList();
        picker.ItemsSource = lista;
        picker.SelectedItem = lista.FirstOrDefault(o => o.Id == idSelecionado) ?? lista.FirstOrDefault();
    }

    private static int? ObterId(Picker picker) => (picker.SelectedItem as OpcaoFiltro)?.Id;

    private async void OnAplicarClicked(object? sender, EventArgs e)
    {
        _viewModel.AplicarFiltros(
            BuscaEntry.Text,
            ObterId(SituacaoPicker),
            ObterId(DisciplinaPicker));
        await Navigation.PopModalAsync();
    }

    private async void OnLimparClicked(object? sender, EventArgs e)
    {
        _viewModel.LimparFiltros();
        await Navigation.PopModalAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
