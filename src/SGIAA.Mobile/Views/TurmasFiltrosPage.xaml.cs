using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class TurmasFiltrosPage : ContentPage
{
    private readonly TurmasViewModel _viewModel;

    public TurmasFiltrosPage(TurmasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;

        BuscaEntry.Text = viewModel.Busca;
        ConfigurarPicker(CursoPicker, viewModel.OpcoesCursos, viewModel.CursoId);
        ConfigurarPicker(SituacaoPicker, viewModel.OpcoesSituacao, viewModel.SituacaoId);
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
        _viewModel.AplicarFiltros(BuscaEntry.Text, ObterId(CursoPicker), ObterId(SituacaoPicker));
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
