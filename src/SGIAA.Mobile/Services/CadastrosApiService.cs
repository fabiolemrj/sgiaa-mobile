using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.Services;

/// <summary>Consultas de apoio do Mobile (escopo somente leitura).</summary>
public class CadastrosApiService
{
    private readonly ApiClient _api;

    private List<Instrutor>? _instrutores;
    private List<Turma>? _turmas;
    private List<Disciplina>? _disciplinas;
    private List<Curso>? _cursos;

    public CadastrosApiService(ApiClient api) => _api = api;

    public async Task<List<Instrutor>> ListarInstrutoresAsync(
        bool forcar = false,
        CancellationToken ct = default)
    {
        if (_instrutores is null || forcar)
        {
            _instrutores = await _api.GetAsync<List<Instrutor>>("instrutores", ct);
        }

        return _instrutores;
    }

    public async Task<List<Turma>> ListarTurmasAsync(
        bool forcar = false,
        CancellationToken ct = default)
    {
        if (_turmas is null || forcar)
        {
            _turmas = await _api.GetAsync<List<Turma>>("turmas", ct);
        }

        return _turmas;
    }

    public async Task<List<Disciplina>> ListarDisciplinasAsync(
        bool forcar = false,
        CancellationToken ct = default)
    {
        if (_disciplinas is null || forcar)
        {
            _disciplinas = await _api.GetAsync<List<Disciplina>>("disciplinas", ct);
        }

        return _disciplinas;
    }

    public async Task<List<Curso>> ListarCursosAsync(
        bool forcar = false,
        CancellationToken ct = default)
    {
        if (_cursos is null || forcar)
        {
            _cursos = await _api.GetAsync<List<Curso>>("cursos", ct);
        }

        return _cursos;
    }
}
