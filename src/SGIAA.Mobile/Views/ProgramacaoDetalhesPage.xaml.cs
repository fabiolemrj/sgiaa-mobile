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
            var erros = string.Join("\n", previa.Erros
                .Concat(previa.Programacoes.SelectMany(p => p.Erros))
                .Concat(previa.Programacoes.SelectMany(p => p.Avisos))
                .Distinct());
            await DisplayAlertAsync(
                "Não é possível reorganizar",
                string.IsNullOrWhiteSpace(erros) ? "A prévia retornou inconsistências." : erros,
                "OK");
            return;
        }

        var linhas = previa.Programacoes.Select(programacao =>
        {
            var linha =
                $"Disciplina #{programacao.DisciplinaId} (programação #{programacao.ProgramacaoId})\n" +
                $"  {programacao.EncontrosReorganizados.Count} encontro(s) a reorganizar · {programacao.EncontrosCriados.Count} a criar\n" +
                $"  {programacao.EncontrosRealizadosPreservados} realizado(s), {programacao.EncontrosCanceladosPreservados} cancelado(s) e {programacao.EncontrosFixadosPreservados} fixado(s) preservado(s)\n" +
                $"  Novo período: {FormatarData(programacao.DataInicial)} a {FormatarData(programacao.DataFinal)}";

            return programacao.Avisos.Count > 0
                ? linha + "\n  Avisos: " + string.Join("; ", programacao.Avisos)
                : linha;
        }).ToList();

        var mensagem = linhas.Count == 0
            ? "Nenhuma programação com encontros para reorganizar."
            : string.Join("\n\n", linhas);

        var confirmar = await DisplayAlertAsync("Confirmar reorganização", mensagem, "Confirmar", "Cancelar");
        if (!confirmar)
        {
            return;
        }

        var resultado = await _viewModel.ConfirmarReorganizacaoAsync();
        if (resultado is not null)
        {
            var resumo = resultado.Programacoes.Count == 0
                ? "Nenhuma alteração realizada."
                : string.Join("\n", resultado.Programacoes.Select(p =>
                    $"Disciplina #{p.DisciplinaId}: {p.EncontrosReorganizados} reorganizado(s), {p.EncontrosCriados} criado(s)"));

            await DisplayAlertAsync("Reorganização concluída", resumo, "OK");
        }
    }

    private static string FormatarData(string data)
        => DateTime.TryParse(data, out var valor) ? valor.ToString("dd/MM/yyyy") : data;
}
