using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class InstrutoresViewModel : BaseViewModel
{
    private readonly CadastrosApiService _cadastros;
    private readonly List<InstrutorItem> _todos = [];

    private List<OpcaoFiltro> _opcoesDisciplinas = [new(null, "Todas")];
    private string? _busca;
    private int? _situacaoId;
    private int? _disciplinaId;
    private string _filtrosResumo = "Sem filtros";

    public InstrutoresViewModel(CadastrosApiService cadastros)
    {
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
        LimparFiltrosCommand = new Command(LimparFiltros);
    }

    public ObservableCollection<InstrutorItem> Itens { get; } = [];

    public IReadOnlyList<OpcaoFiltro> OpcoesSituacao { get; } =
    [
        new(null, "Todas"),
        new(1, "Ativo"),
        new(2, "Inativo")
    ];

    public IReadOnlyList<OpcaoFiltro> OpcoesDisciplinas
    {
        get => _opcoesDisciplinas;
        private set
        {
            _opcoesDisciplinas = value.ToList();
            OnPropertyChanged();
        }
    }

    public string? Busca => _busca;

    public int? SituacaoId => _situacaoId;

    public int? DisciplinaId => _disciplinaId;

    public bool TemFiltrosAtivos =>
        !string.IsNullOrWhiteSpace(_busca) || _situacaoId.HasValue || _disciplinaId.HasValue;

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
            var instrutoresTask = _cadastros.ListarInstrutoresAsync(forcar: true);
            var disciplinasTask = _cadastros.ListarDisciplinasAsync(forcar: true);

            await Task.WhenAll(instrutoresTask, disciplinasTask);

            var disciplinas = disciplinasTask.Result.ToDictionary(d => d.Id, d => d.Nome);
            OpcoesDisciplinas = [new OpcaoFiltro(null, "Todas"), .. disciplinasTask.Result
                .OrderBy(d => d.Nome)
                .Select(d => new OpcaoFiltro(d.Id, d.Nome))];

            _todos.Clear();
            foreach (var instrutor in instrutoresTask.Result.OrderBy(i => i.NomeCompleto))
            {
                var disciplinasAptas = instrutor.DisciplinasAptasIds.Distinct().OrderBy(id => id).ToList();
                var nomes = disciplinasAptas
                    .Select(id => disciplinas.TryGetValue(id, out var nome) ? nome : $"Disciplina #{id}")
                    .OrderBy(nome => nome);

                _todos.Add(new InstrutorItem
                {
                    Instrutor = instrutor,
                    DisciplinasAptas = disciplinasAptas,
                    HabilitacoesResumo = disciplinasAptas.Count == 0
                        ? "Sem habilitações"
                        : $"Habilitações: {string.Join(", ", nomes)}"
                });
            }

            ReconstruirItens();
        });
    }

    public void AplicarFiltros(string? busca, int? situacaoId, int? disciplinaId)
    {
        _busca = string.IsNullOrWhiteSpace(busca) ? null : busca.Trim();
        _situacaoId = situacaoId;
        _disciplinaId = disciplinaId;
        AtualizarResumoFiltros();
        ReconstruirItens();
    }

    public void LimparFiltros() => AplicarFiltros(null, null, null);

    private void ReconstruirItens()
    {
        IEnumerable<InstrutorItem> filtrados = _todos;

        if (_situacaoId is int situacao)
        {
            filtrados = filtrados.Where(i => i.Instrutor.Situacao == situacao);
        }

        if (_disciplinaId is int disciplinaId)
        {
            filtrados = filtrados.Where(i => i.DisciplinasAptas.Contains(disciplinaId));
        }

        if (!string.IsNullOrWhiteSpace(_busca))
        {
            filtrados = filtrados.Where(i =>
                FiltroTexto.Contem(i.Instrutor.NomeCompleto, _busca) ||
                FiltroTexto.Contem(i.Instrutor.EmailCorporativo, _busca) ||
                FiltroTexto.Contem(i.Instrutor.EmailPessoal, _busca) ||
                FiltroTexto.Contem(i.Instrutor.TelefonePessoal, _busca) ||
                FiltroTexto.Contem(i.Instrutor.TelefoneAdicional, _busca));
        }

        Itens.Clear();
        foreach (var instrutor in filtrados)
        {
            Itens.Add(instrutor);
        }
    }

    private void AtualizarResumoFiltros()
    {
        var partes = new List<string>();

        if (!string.IsNullOrWhiteSpace(_busca))
        {
            partes.Add($"Busca: {_busca}");
        }

        if (_situacaoId is int situacaoId)
        {
            var nome = OpcoesSituacao.FirstOrDefault(o => o.Id == situacaoId)?.Nome ?? $"#{situacaoId}";
            partes.Add($"Situação: {nome}");
        }

        if (_disciplinaId is int disciplinaId)
        {
            var nome = OpcoesDisciplinas.FirstOrDefault(o => o.Id == disciplinaId)?.Nome
                ?? $"#{disciplinaId}";
            partes.Add($"Disciplina habilitada: {nome}");
        }

        FiltrosResumo = partes.Count == 0 ? "Sem filtros" : string.Join(" · ", partes);
        OnPropertyChanged(nameof(TemFiltrosAtivos));
    }
}
