using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.Services;

public class AgendaApiService
{
    private readonly ApiClient _api;

    public AgendaApiService(ApiClient api) => _api = api;

    public Task<List<AgendaItem>> ConsultarAgendaAsync(
        DateOnly dataInicio,
        DateOnly dataFim,
        int? cursoId = null,
        int? disciplinaId = null,
        int? instrutorId = null,
        int? turmaId = null,
        CancellationToken ct = default)
    {
        var parametros = new List<string>
        {
            $"dataInicio={dataInicio:yyyy-MM-dd}",
            $"dataFim={dataFim:yyyy-MM-dd}"
        };

        if (cursoId is int curso)
        {
            parametros.Add($"cursoId={curso}");
        }

        if (disciplinaId is int disciplina)
        {
            parametros.Add($"disciplinaId={disciplina}");
        }

        if (instrutorId is int instrutor)
        {
            parametros.Add($"instrutorId={instrutor}");
        }

        if (turmaId is int turma)
        {
            parametros.Add($"turmaId={turma}");
        }

        return _api.GetAsync<List<AgendaItem>>($"agenda?{string.Join('&', parametros)}", ct);
    }

    public Task<List<Programacao>> ListarProgramacoesAsync(CancellationToken ct = default)
        => _api.GetAsync<List<Programacao>>("programacoes", ct);

    public Task<Programacao> ObterProgramacaoAsync(int id, CancellationToken ct = default)
        => _api.GetAsync<Programacao>($"programacoes/{id}", ct);

    public Task<List<Encontro>> ListarEncontrosAsync(int programacaoId, CancellationToken ct = default)
        => _api.GetAsync<List<Encontro>>($"encontros?programacaoId={programacaoId}", ct);

    public Task<PreviaReorganizacao> GerarPreviaReorganizacaoAsync(
        int programacaoId,
        CancellationToken ct = default)
        => _api.PostAsync<PreviaReorganizacao>(
            $"agenda/reorganizacoes/previa?programacaoId={programacaoId}",
            ct: ct);

    public Task<ConfirmacaoReorganizacao> ConfirmarReorganizacaoAsync(
        int programacaoId,
        CancellationToken ct = default)
        => _api.PostAsync<ConfirmacaoReorganizacao>(
            $"agenda/reorganizacoes/confirmar?programacaoId={programacaoId}",
            ct: ct);
}
