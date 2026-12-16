using SGIAA.Mobile.ViewModels;

namespace SGIAA.Mobile.Views;

public partial class ProgramacaoDetalhesPage : ContentPage
{
    private readonly ProgramacaoDetalhesViewModel _viewModel;
    private ProgramacaoItem? _item;

    public ProgramacaoDetalhesPage(ProgramacaoDetalhesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void Iniciar(ProgramacaoItem item)
    {
        _item = item;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_item is not null)
        {
            var item = _item;
            _item = null;
            await _viewModel.CarregarAsync(item);
        }
    }

    private async void OnReorganizarClicked(object? sender, EventArgs e)
    {
        var previa = await _viewModel.GerarPreviaAsync();
        if (previa is null)
        {
            return;
        }

        if (!previa.Completa)
        {
            var erros = string.Join("\n", previa.Erros.Concat(previa.Avisos));
            await DisplayAlertAsync(
                "Não é possível reorganizar",
                string.IsNullOrWhiteSpace(erros) ? "A prévia retornou inconsistências." : erros,
                "OK");
            return;
        }

        var mensagem =
            $"Encontros removidos: {previa.EncontrosRemovidos.Count}\n" +
            $"Encontros criados: {previa.EncontrosCriados.Count}\n" +
            $"Encontros realizados preservados: {previa.EncontrosRealizadosPreservados}";

        if (previa.Avisos.Count > 0)
        {
            mensagem += "\n\nAvisos:\n" + string.Join("\n", previa.Avisos);
        }

        var confirmar = await DisplayAlertAsync("Confirmar reorganização", mensagem, "Confirmar", "Cancelar");
        if (!confirmar)
        {
            return;
        }

        var resultado = await _viewModel.ConfirmarReorganizacaoAsync();
        if (resultado is not null)
        {
            await DisplayAlertAsync(
                "Reorganização concluída",
                $"Encontros removidos: {resultado.EncontrosRemovidos}\n" +
                $"Encontros criados: {resultado.EncontrosCriados}",
                "OK");
        }
    }
}
