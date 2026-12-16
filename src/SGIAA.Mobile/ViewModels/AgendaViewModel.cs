using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class AgendaViewModel : BaseViewModel
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private readonly AgendaApiService _agenda;
    private readonly CadastrosApiService _cadastros;
    private readonly List<AgendaItem> _itensPeriodo = [];

    private CancellationTokenSource? _consultaCts;
    private bool _opcoesCarregadas;
    private bool _exibindoCalendario = true;
    private ModoCalendario _modo = ModoCalendario.Mes;
    private DateOnly _dataAncora = DateOnly.FromDateTime(DateTime.Today);
    private DateOnly _dataSelecionada = DateOnly.FromDateTime(DateTime.Today);
    private DateTime _dataInicioLista = DateTime.Today;
    private DateTime _dataFimLista = DateTime.Today.AddDays(7);
    private string _filtrosResumo = "Sem filtros";

    public AgendaViewModel(AgendaApiService agenda, CadastrosApiService cadastros)
    {
        _agenda = agenda;
        _cadastros = cadastros;

        AtualizarCommand = new Command(async () => await RecarregarAsync());
        AnteriorCommand = new Command(async () => await NavegarAsync(-1));
        ProximoCommand = new Command(async () => await NavegarAsync(1));
        HojeCommand = new Command(async () => await IrParaHojeAsync());
        ExibirCalendarioCommand = new Command(async () => await DefinirExibicaoAsync(true));
        ExibirListaCommand = new Command(async () => await DefinirExibicaoAsync(false));
        ModoMesCommand = new Command(async () => await DefinirModoAsync(ModoCalendario.Mes));
        ModoSemanaCommand = new Command(async () => await DefinirModoAsync(ModoCalendario.Semana));
        ModoDiaCommand = new Command(async () => await DefinirModoAsync(ModoCalendario.Dia));
        AplicarPeriodoListaCommand = new Command(async () => await RecarregarAsync());
        AtalhoHojeListaCommand = new Command(async () => await DefinirPeriodoListaAsync(0));
        AtalhoSemanaListaCommand = new Command(async () => await DefinirPeriodoListaAsync(1));
        AtalhoMesListaCommand = new Command(async () => await DefinirPeriodoListaAsync(2));
        LimparFiltrosCommand = new Command(async () => await LimparFiltrosAsync());
    }

    public ObservableCollection<CalendarioDiaCelula> CelulasMes { get; } = [];

    public ObservableCollection<CalendarioDiaCelula> CelulasSemana { get; } = [];

    public ObservableCollection<AgendaEventoItem> EventosExibidos { get; } = [];

    public List<OpcaoFiltro> OpcoesCursos { get; private set; } = [new OpcaoFiltro(null, "Todos")];

    public List<OpcaoFiltro> OpcoesDisciplinas { get; private set; } = [new OpcaoFiltro(null, "Todas")];

    public List<OpcaoFiltro> OpcoesInstrutores { get; private set; } = [new OpcaoFiltro(null, "Todos")];

    public List<OpcaoFiltro> OpcoesTurmas { get; private set; } = [new OpcaoFiltro(null, "Todas")];

    public int? CursoId { get; private set; }

    public int? DisciplinaId { get; private set; }

    public int? InstrutorId { get; private set; }

    public int? TurmaId { get; private set; }

    public bool ExibindoCalendario => _exibindoCalendario;

    public bool ExibindoLista => !_exibindoCalendario;

    public bool MostrarMes => ExibindoCalendario && _modo == ModoCalendario.Mes;

    public bool MostrarSemana => ExibindoCalendario && _modo == ModoCalendario.Semana;

    public bool ModoMes => _modo == ModoCalendario.Mes;

    public bool ModoSemana => _modo == ModoCalendario.Semana;

    public bool ModoDia => _modo == ModoCalendario.Dia;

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

    public bool TemFiltrosAtivos => CursoId.HasValue || DisciplinaId.HasValue || InstrutorId.HasValue || TurmaId.HasValue;

    public string PeriodoRotulo
    {
        get
        {
            if (!ExibindoCalendario)
            {
                return "Período";
            }

            if (_modo == ModoCalendario.Mes)
            {
                return Capitalizar(_dataAncora.ToString("MMMM 'de' yyyy", Cultura));
            }

            if (_modo == ModoCalendario.Semana)
            {
                var inicio = InicioDaSemana(_dataAncora);
                return $"{inicio:dd/MM} – {inicio.AddDays(6):dd/MM/yyyy}";
            }

            return Capitalizar(_dataSelecionada.ToString("dddd, dd 'de' MMMM 'de' yyyy", Cultura));
        }
    }

    public string TituloLista => ExibindoCalendario
        ? $"Encontros de {_dataSelecionada.ToString("dd/MM/yyyy", Cultura)}"
        : $"Encontros de {DataInicioLista:dd/MM/yyyy} a {DataFimLista:dd/MM/yyyy}";

    public string MensagemVazio => ExibindoCalendario
        ? $"Nenhum encontro em {_dataSelecionada.ToString("dd/MM/yyyy", Cultura)}."
        : "Nenhum encontro no período selecionado.";

    public DateTime DataInicioLista
    {
        get => _dataInicioLista;
        set
        {
            if (_dataInicioLista == value)
            {
                return;
            }

            _dataInicioLista = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TituloLista));
        }
    }

    public DateTime DataFimLista
    {
        get => _dataFimLista;
        set
        {
            if (_dataFimLista == value)
            {
                return;
            }

            _dataFimLista = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TituloLista));
        }
    }

    public ICommand AtualizarCommand { get; }

    public ICommand AnteriorCommand { get; }

    public ICommand ProximoCommand { get; }

    public ICommand HojeCommand { get; }

    public ICommand ExibirCalendarioCommand { get; }

    public ICommand ExibirListaCommand { get; }

    public ICommand ModoMesCommand { get; }

    public ICommand ModoSemanaCommand { get; }

    public ICommand ModoDiaCommand { get; }

    public ICommand AplicarPeriodoListaCommand { get; }

    public ICommand AtalhoHojeListaCommand { get; }

    public ICommand AtalhoSemanaListaCommand { get; }

    public ICommand AtalhoMesListaCommand { get; }

    public ICommand LimparFiltrosCommand { get; }

    public Task CarregarAsync() => RecarregarAsync();

    public void SelecionarDia(CalendarioDiaCelula celula)
    {
        _dataSelecionada = celula.Data;

        if (_modo is ModoCalendario.Semana or ModoCalendario.Dia)
        {
            _dataAncora = _dataSelecionada;
        }

        MontarCelulas();
        AtualizarExibicao();
    }

    public async Task AplicarFiltrosAsync(int? cursoId, int? disciplinaId, int? instrutorId, int? turmaId)
    {
        CursoId = cursoId;
        DisciplinaId = disciplinaId;
        InstrutorId = instrutorId;
        TurmaId = turmaId;
        AtualizarResumoFiltros();
        await RecarregarAsync();
    }

    public Task LimparFiltrosAsync() => AplicarFiltrosAsync(null, null, null, null);

    private async Task DefinirExibicaoAsync(bool calendario)
    {
        if (_exibindoCalendario == calendario)
        {
            return;
        }

        _exibindoCalendario = calendario;
        if (calendario)
        {
            _dataAncora = _dataSelecionada;
        }

        NotificarEstadoExibicao();
        await RecarregarAsync();
    }

    private async Task DefinirModoAsync(ModoCalendario modo)
    {
        if (_modo == modo && ExibindoCalendario)
        {
            return;
        }

        _modo = modo;
        if (modo is ModoCalendario.Mes or ModoCalendario.Semana)
        {
            _dataAncora = _dataSelecionada;
        }

        NotificarEstadoExibicao();
        await RecarregarAsync();
    }

    private async Task NavegarAsync(int delta)
    {
        if (!ExibindoCalendario)
        {
            return;
        }

        if (_modo == ModoCalendario.Mes)
        {
            var primeiro = new DateOnly(_dataAncora.Year, _dataAncora.Month, 1).AddMonths(delta);
            _dataAncora = primeiro;
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            _dataSelecionada = primeiro.Year == hoje.Year && primeiro.Month == hoje.Month ? hoje : primeiro;
        }
        else if (_modo == ModoCalendario.Semana)
        {
            var inicio = InicioDaSemana(_dataAncora).AddDays(delta * 7);
            _dataAncora = inicio;
            _dataSelecionada = inicio;
        }
        else
        {
            _dataSelecionada = _dataSelecionada.AddDays(delta);
            _dataAncora = _dataSelecionada;
        }

        NotificarTextos();
        await RecarregarAsync();
    }

    private async Task IrParaHojeAsync()
    {
        if (!ExibindoCalendario)
        {
            return;
        }

        var hoje = DateOnly.FromDateTime(DateTime.Today);
        _dataAncora = hoje;
        _dataSelecionada = hoje;
        NotificarTextos();
        await RecarregarAsync();
    }

    private async Task DefinirPeriodoListaAsync(int atalho)
    {
        var hoje = DateTime.Today;

        if (atalho == 0)
        {
            DataInicioLista = hoje;
            DataFimLista = hoje;
        }
        else if (atalho == 1)
        {
            var inicio = hoje.AddDays(-(((int)hoje.DayOfWeek + 6) % 7));
            DataInicioLista = inicio;
            DataFimLista = inicio.AddDays(6);
        }
        else
        {
            var primeiro = new DateTime(hoje.Year, hoje.Month, 1);
            DataInicioLista = primeiro;
            DataFimLista = primeiro.AddMonths(1).AddDays(-1);
        }

        await RecarregarAsync();
    }

    private async Task RecarregarAsync()
    {
        if (!ExibindoCalendario &&
            DateOnly.FromDateTime(DataFimLista) < DateOnly.FromDateTime(DataInicioLista))
        {
            Erro = "A data final não pode ser anterior à data inicial.";
            return;
        }

        var anterior = _consultaCts;
        if (anterior is not null)
        {
            try
            {
                anterior.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Fonte já finalizada pela requisição anterior.
            }
        }

        var cts = new CancellationTokenSource();
        _consultaCts = cts;

        IsBusy = true;
        Erro = null;

        try
        {
            await GarantirOpcoesFiltroAsync(cts.Token);

            var (inicio, fim) = PeriodoConsulta();
            var itens = await _agenda.ConsultarAgendaAsync(
                inicio,
                fim,
                CursoId,
                DisciplinaId,
                InstrutorId,
                TurmaId,
                cts.Token);

            if (cts.IsCancellationRequested)
            {
                return;
            }

            _itensPeriodo.Clear();
            _itensPeriodo.AddRange(itens);
            MontarCelulas();
            AtualizarExibicao();
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // Requisição substituída por uma navegação/filtro mais recente.
        }
        catch (SessaoExpiradaException)
        {
            // O ApiClient já limpou a sessão e solicita o retorno ao login.
        }
        catch (ApiException ex)
        {
            if (!cts.IsCancellationRequested)
            {
                Erro = ex.Message;
            }
        }
        catch (TaskCanceledException)
        {
            if (!cts.IsCancellationRequested)
            {
                Erro = "Tempo limite excedido ao comunicar com a API.";
            }
        }
        catch (HttpRequestException)
        {
            if (!cts.IsCancellationRequested)
            {
                Erro = "Não foi possível conectar ao servidor. Verifique a rede.";
            }
        }
        catch (Exception ex)
        {
            if (!cts.IsCancellationRequested)
            {
                Erro = $"Erro inesperado: {ex.Message}";
            }
        }
        finally
        {
            if (ReferenceEquals(_consultaCts, cts))
            {
                _consultaCts = null;
                IsBusy = false;
            }

            cts.Dispose();
        }
    }

    private async Task GarantirOpcoesFiltroAsync(CancellationToken ct)
    {
        if (_opcoesCarregadas)
        {
            return;
        }

        var cursosTask = _cadastros.ListarCursosAsync(ct: ct);
        var disciplinasTask = _cadastros.ListarDisciplinasAsync(ct: ct);
        var instrutoresTask = _cadastros.ListarInstrutoresAsync(ct: ct);
        var turmasTask = _cadastros.ListarTurmasAsync(ct: ct);

        await Task.WhenAll(cursosTask, disciplinasTask, instrutoresTask, turmasTask);

        var cursos = new List<OpcaoFiltro> { new(null, "Todos") };
        cursos.AddRange(cursosTask.Result
            .Where(c => c.Situacao == 1)
            .OrderBy(c => c.Nome)
            .Select(c => new OpcaoFiltro(c.Id, c.Nome)));

        var disciplinas = new List<OpcaoFiltro> { new(null, "Todas") };
        disciplinas.AddRange(disciplinasTask.Result
            .Where(d => d.Situacao == 1)
            .OrderBy(d => d.Nome)
            .Select(d => new OpcaoFiltro(d.Id, d.Nome)));

        var instrutores = new List<OpcaoFiltro> { new(null, "Todos") };
        instrutores.AddRange(instrutoresTask.Result
            .OrderBy(i => i.NomeCompleto)
            .Select(i => new OpcaoFiltro(i.Id, i.NomeCompleto)));

        var turmas = new List<OpcaoFiltro> { new(null, "Todas") };
        turmas.AddRange(turmasTask.Result
            .OrderBy(t => t.Codigo)
            .Select(t => new OpcaoFiltro(t.Id, t.Codigo)));

        OpcoesCursos = cursos;
        OpcoesDisciplinas = disciplinas;
        OpcoesInstrutores = instrutores;
        OpcoesTurmas = turmas;
        _opcoesCarregadas = true;

        OnPropertyChanged(nameof(OpcoesCursos));
        OnPropertyChanged(nameof(OpcoesDisciplinas));
        OnPropertyChanged(nameof(OpcoesInstrutores));
        OnPropertyChanged(nameof(OpcoesTurmas));
        AtualizarResumoFiltros();
    }

    private (DateOnly Inicio, DateOnly Fim) PeriodoConsulta()
    {
        if (!ExibindoCalendario)
        {
            return (DateOnly.FromDateTime(DataInicioLista), DateOnly.FromDateTime(DataFimLista));
        }

        if (_modo == ModoCalendario.Mes)
        {
            var primeiro = new DateOnly(_dataAncora.Year, _dataAncora.Month, 1);
            var inicio = InicioDaSemana(primeiro);
            return (inicio, inicio.AddDays(41));
        }

        if (_modo == ModoCalendario.Semana)
        {
            var inicio = InicioDaSemana(_dataAncora);
            return (inicio, inicio.AddDays(6));
        }

        return (_dataSelecionada, _dataSelecionada);
    }

    private void MontarCelulas()
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var contagem = _itensPeriodo
            .GroupBy(i => i.DataDateOnly)
            .ToDictionary(g => g.Key, g => g.Count());

        var primeiro = new DateOnly(_dataAncora.Year, _dataAncora.Month, 1);
        var inicioGrade = InicioDaSemana(primeiro);
        var mes = new List<CalendarioDiaCelula>(42);

        for (var i = 0; i < 42; i++)
        {
            var data = inicioGrade.AddDays(i);
            mes.Add(new CalendarioDiaCelula
            {
                Data = data,
                NoMesAtual = data.Month == primeiro.Month && data.Year == primeiro.Year,
                Hoje = data == hoje,
                Selecionado = data == _dataSelecionada,
                QuantidadeEventos = contagem.GetValueOrDefault(data)
            });
        }

        Substituir(CelulasMes, mes);

        var inicioSemana = InicioDaSemana(_modo == ModoCalendario.Semana ? _dataAncora : _dataSelecionada);
        var semana = new List<CalendarioDiaCelula>(7);

        for (var i = 0; i < 7; i++)
        {
            var data = inicioSemana.AddDays(i);
            semana.Add(new CalendarioDiaCelula
            {
                Data = data,
                Hoje = data == hoje,
                Selecionado = data == _dataSelecionada,
                QuantidadeEventos = contagem.GetValueOrDefault(data)
            });
        }

        Substituir(CelulasSemana, semana);
    }

    private void AtualizarExibicao()
    {
        IEnumerable<AgendaItem> origem = ExibindoCalendario
            ? _itensPeriodo.Where(i => i.DataDateOnly == _dataSelecionada)
            : _itensPeriodo;

        var itens = origem
            .OrderBy(i => i.DataDateOnly)
            .ThenBy(i => i.HoraInicio)
            .ThenBy(i => i.EncontroId)
            .Select(i => new AgendaEventoItem { Item = i })
            .ToList();

        Substituir(EventosExibidos, itens);
        NotificarTextos();
    }

    private void AtualizarResumoFiltros()
    {
        var partes = new List<string>();

        if (CursoId is int cursoId)
        {
            partes.Add($"Curso: {NomePorId(OpcoesCursos, cursoId)}");
        }

        if (DisciplinaId is int disciplinaId)
        {
            partes.Add($"Disciplina: {NomePorId(OpcoesDisciplinas, disciplinaId)}");
        }

        if (InstrutorId is int instrutorId)
        {
            partes.Add($"Instrutor: {NomePorId(OpcoesInstrutores, instrutorId)}");
        }

        if (TurmaId is int turmaId)
        {
            partes.Add($"Turma: {NomePorId(OpcoesTurmas, turmaId)}");
        }

        FiltrosResumo = partes.Count == 0 ? "Sem filtros" : string.Join(" · ", partes);
        OnPropertyChanged(nameof(TemFiltrosAtivos));
    }

    private void NotificarEstadoExibicao()
    {
        OnPropertyChanged(nameof(ExibindoCalendario));
        OnPropertyChanged(nameof(ExibindoLista));
        OnPropertyChanged(nameof(MostrarMes));
        OnPropertyChanged(nameof(MostrarSemana));
        OnPropertyChanged(nameof(ModoMes));
        OnPropertyChanged(nameof(ModoSemana));
        OnPropertyChanged(nameof(ModoDia));
        NotificarTextos();
    }

    private void NotificarTextos()
    {
        OnPropertyChanged(nameof(PeriodoRotulo));
        OnPropertyChanged(nameof(TituloLista));
        OnPropertyChanged(nameof(MensagemVazio));
    }

    private static void Substituir<T>(ObservableCollection<T> colecao, IEnumerable<T> itens)
    {
        colecao.Clear();
        foreach (var item in itens)
        {
            colecao.Add(item);
        }
    }

    private static string NomePorId(IReadOnlyList<OpcaoFiltro> opcoes, int id)
        => opcoes.FirstOrDefault(o => o.Id == id)?.Nome ?? $"#{id}";

    private static DateOnly InicioDaSemana(DateOnly data)
    {
        var diferenca = ((int)data.DayOfWeek + 6) % 7;
        return data.AddDays(-diferenca);
    }

    private static string Capitalizar(string texto)
        => string.IsNullOrEmpty(texto)
            ? texto
            : char.ToUpper(texto[0], Cultura) + texto[1..];
}
