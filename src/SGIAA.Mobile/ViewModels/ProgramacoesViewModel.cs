using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class ProgramacoesViewModel : BaseViewModel
{
    private readonly AgendaApiService _agenda;
    private readonly CadastrosApiService _cadastros;

    public ProgramacoesViewModel(AgendaApiService agenda, CadastrosApiService cadastros)
    {
        _agenda = agenda;
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
    }

    public ObservableCollection<ProgramacaoItem> Itens { get; } = [];

    public ICommand AtualizarCommand { get; }

    public async Task CarregarAsync()
    {
        await ExecutarAsync(async () =>
        {
            var programacoesTask = _agenda.ListarProgramacoesAsync();
            var disciplinasTask = _cadastros.ListarDisciplinasAsync();
            var turmasTask = _cadastros.ListarTurmasAsync();

            await Task.WhenAll(programacoesTask, disciplinasTask, turmasTask);

            var disciplinas = disciplinasTask.Result.ToDictionary(d => d.Id, d => d.Nome);
            var turmas = turmasTask.Result.ToDictionary(t => t.Id, t => t.Codigo);

            Itens.Clear();
            foreach (var programacao in programacoesTask.Result.OrderBy(p => p.DataInicial).ThenBy(p => p.Id))
            {
                Itens.Add(new ProgramacaoItem
                {
                    Programacao = programacao,
                    DisciplinaNome = disciplinas.TryGetValue(programacao.DisciplinaId, out var disciplinaNome)
                        ? disciplinaNome
                        : $"Disciplina #{programacao.DisciplinaId}",
                    TurmaCodigo = turmas.TryGetValue(programacao.TurmaId, out var turmaCodigo)
                        ? turmaCodigo
                        : $"#{programacao.TurmaId}"
                });
            }
        });
    }
}
