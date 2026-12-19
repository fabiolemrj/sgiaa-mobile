using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class ProgramacoesViewModel : BaseViewModel
{
    private readonly AgendaApiService _agenda;
    private readonly CadastrosApiService _cadastros;
    private readonly List<ProgramacaoItem> _todosItens = [];

    private List<OpcaoFiltro> _opcoesCursos = [new(null, "Todos")];
    private List<OpcaoFiltro> _opcoesDisciplinas = [new(null, "Todas")];
    private List<OpcaoFiltro> _opcoesInstrutores = [new(null, "Todos")];
    private List<OpcaoFiltro> _opcoesTurmas = [new(null, "Todas")];

    private int? _cursoId;
    private int? _disciplinaId;
    private int? _instrutorId;
    private int? _turmaId;
    private string _filtrosResumo = "Sem filtros";

    public ProgramacoesViewModel(AgendaApiService agenda, CadastrosApiService cadastros)
    {
        _agenda = agenda;
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
        LimparFiltrosCommand = new Command(LimparFiltros);
    }

    public ObservableCollection<ProgramacaoItem> Itens { get; } = [];

    public IReadOnlyList<OpcaoFiltro> OpcoesCursos
    {
        get => _opcoesCursos;
        private set
        {
            _opcoesCursos = value.ToList();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OpcaoFiltro> OpcoesDisciplinas
    {
        get => _opcoesDisciplinas;
        private set
        {
            _opcoesDisciplinas = value.ToList();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OpcaoFiltro> OpcoesInstrutores
    {
        get => _opcoesInstrutores;
        private set
        {
            _opcoesInstrutores = value.ToList();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OpcaoFiltro> OpcoesTurmas
    {
        get => _opcoesTurmas;
        private set
        {
            _opcoesTurmas = value.ToList();
            OnPropertyChanged();
        }
    }

    public int? CursoId => _cursoId;

    public int? DisciplinaId => _disciplinaId;

    public int? InstrutorId => _instrutorId;

    public int? TurmaId => _turmaId;

    public bool TemFiltrosAtivos =>
        _cursoId.HasValue || _disciplinaId.HasValue || _instrutorId.HasValue || _turmaId.HasValue;

    public string FiltrosResumo
    {
        get => _filtrosResumo;
        private set
        {
            if (_filtrosResumo == value)
            {
                return;
            }

            _filtrosResumo = value;
            OnPropertyChanged();
        }
    }

    public ICommand AtualizarCommand { get; }

    public ICommand LimparFiltrosCommand { get; }

    public async Task CarregarAsync()
    {
        await ExecutarAsync(async () =>
        {
            var programacoesTask = _agenda.ListarProgramacoesAsync();
            var disciplinasTask = _cadastros.ListarDisciplinasAsync();
            var turmasTask = _cadastros.ListarTurmasAsync();
            var cursosTask = _cadastros.ListarCursosAsync();
            var instrutoresTask = _cadastros.ListarInstrutoresAsync();

            await Task.WhenAll(programacoesTask, disciplinasTask, turmasTask, cursosTask, instrutoresTask);

            var disciplinas = disciplinasTask.Result.ToDictionary(d => d.Id, d => d.Nome);
            var turmas = turmasTask.Result.ToDictionary(t => t.Id, t => t.Codigo);
            var instrutores = instrutoresTask.Result.ToDictionary(i => i.Id, i => i.NomeCompleto);

            OpcoesCursos = [new OpcaoFiltro(null, "Todos"), .. cursosTask.Result
                .OrderBy(c => c.Nome)
                .Select(c => new OpcaoFiltro(c.Id, c.Nome))];
            OpcoesDisciplinas = [new OpcaoFiltro(null, "Todas"), .. disciplinasTask.Result
                .OrderBy(d => d.Nome)
                .Select(d => new OpcaoFiltro(d.Id, d.Nome))];
            OpcoesInstrutores = [new OpcaoFiltro(null, "Todos"), .. instrutoresTask.Result
                .OrderBy(i => i.NomeCompleto)
                .Select(i => new OpcaoFiltro(i.Id, i.NomeCompleto))];
            OpcoesTurmas = [new OpcaoFiltro(null, "Todas"), .. turmasTask.Result
                .OrderBy(t => t.Codigo)
                .Select(t => new OpcaoFiltro(t.Id, t.Codigo))];

            _todosItens.Clear();
            foreach (var programacao in programacoesTask.Result.OrderBy(p => p.DataInicial).ThenBy(p => p.Id))
            {
                _todosItens.Add(new ProgramacaoItem
                {
                    Programacao = programacao,
                    DisciplinaNome = disciplinas.TryGetValue(programacao.DisciplinaId, out var disciplinaNome)
                        ? disciplinaNome
                        : $"Disciplina #{programacao.DisciplinaId}",
                    TurmaCodigo = turmas.TryGetValue(programacao.TurmaId, out var turmaCodigo)
                        ? turmaCodigo
                        : $"#{programacao.TurmaId}",
                    InstrutorNome = programacao.InstrutorId is int instrutorId
                        ? instrutores.TryGetValue(instrutorId, out var instrutorNome)
                            ? instrutorNome
                            : $"#{instrutorId}"
                        : "—"
                });
            }

            AtualizarResumoFiltros();
            ReconstruirItens();
        });
    }

    public void AplicarFiltros(int? cursoId, int? disciplinaId, int? instrutorId, int? turmaId)
    {
        _cursoId = cursoId;
        _disciplinaId = disciplinaId;
        _instrutorId = instrutorId;
        _turmaId = turmaId;
        AtualizarResumoFiltros();
        ReconstruirItens();
    }

    public void LimparFiltros() => AplicarFiltros(null, null, null, null);

    private void ReconstruirItens()
    {
        IEnumerable<ProgramacaoItem> filtrados = _todosItens;

        if (_cursoId is int cursoId)
        {
            filtrados = filtrados.Where(p => p.Programacao.CursoId == cursoId);
        }

        if (_disciplinaId is int disciplinaId)
        {
            filtrados = filtrados.Where(p => p.Programacao.DisciplinaId == disciplinaId);
        }

        if (_instrutorId is int instrutorId)
        {
            filtrados = filtrados.Where(p => p.Programacao.InstrutorId == instrutorId);
        }

        if (_turmaId is int turmaId)
        {
            filtrados = filtrados.Where(p => p.Programacao.TurmaId == turmaId);
        }

        Itens.Clear();
        foreach (var item in filtrados)
        {
            Itens.Add(item);
        }
    }

    private void AtualizarResumoFiltros()
    {
        var partes = new List<string>();

        if (_cursoId is int cursoId)
        {
            partes.Add($"Curso: {NomePorId(OpcoesCursos, cursoId)}");
        }

        if (_disciplinaId is int disciplinaId)
        {
            partes.Add($"Disciplina: {NomePorId(OpcoesDisciplinas, disciplinaId)}");
        }

        if (_instrutorId is int instrutorId)
        {
            partes.Add($"Instrutor: {NomePorId(OpcoesInstrutores, instrutorId)}");
        }

        if (_turmaId is int turmaId)
        {
            partes.Add($"Turma: {NomePorId(OpcoesTurmas, turmaId)}");
        }

        FiltrosResumo = partes.Count == 0 ? "Sem filtros" : string.Join(" · ", partes);
        OnPropertyChanged(nameof(TemFiltrosAtivos));
    }

    private static string NomePorId(IReadOnlyList<OpcaoFiltro> opcoes, int id)
        => opcoes.FirstOrDefault(o => o.Id == id)?.Nome ?? $"#{id}";
}
