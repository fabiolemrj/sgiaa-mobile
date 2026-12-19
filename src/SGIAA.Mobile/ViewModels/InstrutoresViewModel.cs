using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class InstrutoresViewModel : BaseViewModel
{
    private readonly CadastrosApiService _cadastros;
    private readonly List<Instrutor> _todos = [];

    private string? _busca;
    private int? _situacaoId;
    private string _filtrosResumo = "Sem filtros";

    public InstrutoresViewModel(CadastrosApiService cadastros)
    {
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
        LimparFiltrosCommand = new Command(LimparFiltros);
    }

    public ObservableCollection<Instrutor> Itens { get; } = [];

    public IReadOnlyList<OpcaoFiltro> OpcoesSituacao { get; } =
    [
        new(null, "Todas"),
        new(1, "Ativo"),
        new(2, "Inativo")
    ];

    public string? Busca => _busca;

    public int? SituacaoId => _situacaoId;

    public bool TemFiltrosAtivos => !string.IsNullOrWhiteSpace(_busca) || _situacaoId.HasValue;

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
            var instrutores = await _cadastros.ListarInstrutoresAsync(forcar: true);

            _todos.Clear();
            _todos.AddRange(instrutores.OrderBy(i => i.NomeCompleto));
            ReconstruirItens();
        });
    }

    public void AplicarFiltros(string? busca, int? situacaoId)
    {
        _busca = string.IsNullOrWhiteSpace(busca) ? null : busca.Trim();
        _situacaoId = situacaoId;
        AtualizarResumoFiltros();
        ReconstruirItens();
    }

    public void LimparFiltros() => AplicarFiltros(null, null);

    private void ReconstruirItens()
    {
        IEnumerable<Instrutor> filtrados = _todos;

        if (_situacaoId is int situacao)
        {
            filtrados = filtrados.Where(i => i.Situacao == situacao);
        }

        if (!string.IsNullOrWhiteSpace(_busca))
        {
            filtrados = filtrados.Where(i =>
                FiltroTexto.Contem(i.NomeCompleto, _busca) ||
                FiltroTexto.Contem(i.EmailCorporativo, _busca) ||
                FiltroTexto.Contem(i.EmailPessoal, _busca) ||
                FiltroTexto.Contem(i.TelefonePessoal, _busca) ||
                FiltroTexto.Contem(i.TelefoneAdicional, _busca));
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

        FiltrosResumo = partes.Count == 0 ? "Sem filtros" : string.Join(" · ", partes);
        OnPropertyChanged(nameof(TemFiltrosAtivos));
    }
}
