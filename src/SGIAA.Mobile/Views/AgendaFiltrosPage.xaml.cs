using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class AgendaFiltrosPage : ContentPage
{
    private readonly AgendaViewModel _viewModel;

    public AgendaFiltrosPage(AgendaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;

        ConfigurarPicker(CursoPicker, viewModel.OpcoesCursos, viewModel.CursoId);
        ConfigurarPicker(DisciplinaPicker, viewModel.OpcoesDisciplinas, viewModel.DisciplinaId);
        ConfigurarPicker(InstrutorPicker, viewModel.OpcoesInstrutores, viewModel.InstrutorId);
        ConfigurarPicker(TurmaPicker, viewModel.OpcoesTurmas, viewModel.TurmaId);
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
        await _viewModel.AplicarFiltrosAsync(
            ObterId(CursoPicker),
            ObterId(DisciplinaPicker),
            ObterId(InstrutorPicker),
            ObterId(TurmaPicker));
        await Navigation.PopModalAsync();
    }

    private async void OnLimparClicked(object? sender, EventArgs e)
    {
        await _viewModel.LimparFiltrosAsync();
        await Navigation.PopModalAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
