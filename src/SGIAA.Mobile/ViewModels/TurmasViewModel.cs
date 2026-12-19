using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class TurmasViewModel : BaseViewModel
{
    private readonly CadastrosApiService _cadastros;
    private readonly List<TurmaItem> _todosItens = [];

    private List<OpcaoFiltro> _opcoesCursos = [new(null, "Todos")];
    private string? _busca;
    private int? _cursoId;
    private int? _situacaoId;
    private string _filtrosResumo = "Sem filtros";

    public TurmasViewModel(CadastrosApiService cadastros)
    {
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
        LimparFiltrosCommand = new Command(LimparFiltros);
    }

    public ObservableCollection<TurmaItem> Itens { get; } = [];

    public IReadOnlyList<OpcaoFiltro> OpcoesCursos
    {
        get => _opcoesCursos;
        private set
        {
            _opcoesCursos = value.ToList();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OpcaoFiltro> OpcoesSituacao { get; } =
    [
        new(null, "Todas"),
        new(1, "Ativa"),
        new(2, "Concluída"),
        new(3, "Cancelada")
    ];

    public string? Busca => _busca;

    public int? CursoId => _cursoId;

    public int? SituacaoId => _situacaoId;

    public bool TemFiltrosAtivos =>
        !string.IsNullOrWhiteSpace(_busca) || _cursoId.HasValue || _situacaoId.HasValue;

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
            var turmasTask = _cadastros.ListarTurmasAsync(forcar: true);
            var cursosTask = _cadastros.ListarCursosAsync();

            await Task.WhenAll(turmasTask, cursosTask);

            var cursos = cursosTask.Result;
            var cursosPorId = cursos.ToDictionary(c => c.Id, c => c.Nome);

            OpcoesCursos = [new OpcaoFiltro(null, "Todos"), .. cursos
                .OrderBy(c => c.Nome)
                .Select(c => new OpcaoFiltro(c.Id, c.Nome))];

            _todosItens.Clear();
            foreach (var turma in turmasTask.Result.OrderBy(t => t.Codigo))
            {
                _todosItens.Add(new TurmaItem
                {
                    Codigo = turma.Codigo,
                    CursoId = turma.CursoId,
                    CursoNome = cursosPorId.TryGetValue(turma.CursoId, out var nome) ? nome : $"Curso #{turma.CursoId}",
                    Periodo = $"{FormatarData(turma.DataInicio)} a {FormatarData(turma.DataFim)}",
                    AlunosTexto = $"{turma.QuantidadeAlunos} aluno(s)",
                    Situacao = turma.Situacao,
                    SituacaoDescricao = DescricaoSituacao(turma.Situacao)
                });
            }

            AtualizarResumoFiltros();
            ReconstruirItens();
        });
    }

    public void AplicarFiltros(string? busca, int? cursoId, int? situacaoId)
    {
        _busca = string.IsNullOrWhiteSpace(busca) ? null : busca.Trim();
        _cursoId = cursoId;
        _situacaoId = situacaoId;
        AtualizarResumoFiltros();
        ReconstruirItens();
    }

    public void LimparFiltros() => AplicarFiltros(null, null, null);

    private void ReconstruirItens()
    {
        IEnumerable<TurmaItem> filtrados = _todosItens;

        if (_cursoId is int cursoId)
        {
            filtrados = filtrados.Where(t => t.CursoId == cursoId);
        }

        if (_situacaoId is int situacao)
        {
            filtrados = filtrados.Where(t => t.Situacao == situacao);
        }

        if (!string.IsNullOrWhiteSpace(_busca))
        {
            filtrados = filtrados.Where(t =>
                FiltroTexto.Contem(t.Codigo, _busca) ||
                FiltroTexto.Contem(t.CursoNome, _busca));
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

        if (!string.IsNullOrWhiteSpace(_busca))
        {
            partes.Add($"Busca: {_busca}");
        }

        if (_cursoId is int cursoId)
        {
            var nome = OpcoesCursos.FirstOrDefault(o => o.Id == cursoId)?.Nome ?? $"Curso #{cursoId}";
            partes.Add($"Curso: {nome}");
        }

        if (_situacaoId is int situacaoId)
        {
            var nome = OpcoesSituacao.FirstOrDefault(o => o.Id == situacaoId)?.Nome ?? $"#{situacaoId}";
            partes.Add($"Situação: {nome}");
        }

        FiltrosResumo = partes.Count == 0 ? "Sem filtros" : string.Join(" · ", partes);
        OnPropertyChanged(nameof(TemFiltrosAtivos));
    }

    private static string DescricaoSituacao(int situacao) => situacao switch
    {
        1 => "Ativa",
        2 => "Concluída",
        3 => "Cancelada",
        _ => situacao.ToString()
    };

    private static string FormatarData(string valor)
        => DateTime.TryParse(valor, out var data) ? data.ToString("dd/MM/yyyy") : valor;
}
