using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class TurmasViewModel : BaseViewModel
{
    private readonly CadastrosApiService _cadastros;

    public TurmasViewModel(CadastrosApiService cadastros)
    {
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
    }

    public ObservableCollection<TurmaItem> Itens { get; } = [];

    public ICommand AtualizarCommand { get; }

    public async Task CarregarAsync()
    {
        await ExecutarAsync(async () =>
        {
            var turmasTask = _cadastros.ListarTurmasAsync(forcar: true);
            var cursosTask = _cadastros.ListarCursosAsync();

            await Task.WhenAll(turmasTask, cursosTask);

            var cursos = cursosTask.Result.ToDictionary(c => c.Id, c => c.Nome);

            Itens.Clear();
            foreach (var turma in turmasTask.Result.OrderBy(t => t.Codigo))
            {
                Itens.Add(new TurmaItem
                {
                    Codigo = turma.Codigo,
                    CursoNome = cursos.TryGetValue(turma.CursoId, out var nome) ? nome : $"Curso #{turma.CursoId}",
                    Periodo = $"{FormatarData(turma.DataInicio)} a {FormatarData(turma.DataFim)}",
                    AlunosTexto = $"{turma.QuantidadeAlunos} aluno(s)",
                    SituacaoDescricao = turma.Situacao switch
                    {
                        1 => "Ativa",
                        2 => "Concluída",
                        3 => "Cancelada",
                        _ => turma.Situacao.ToString()
                    }
                });
            }
        });
    }

    private static string FormatarData(string valor)
        => DateTime.TryParse(valor, out var data) ? data.ToString("dd/MM/yyyy") : valor;
}
