using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.Services;

public class AuthService
{
    private readonly ApiClient _api;
    private readonly SessaoStore _sessao;

    public AuthService(ApiClient api, SessaoStore sessao)
    {
        _api = api;
        _sessao = sessao;
    }

    public bool Autenticado => _sessao.Autenticado;

    public string? NomeUsuario => _sessao.NomeUsuario;

    public string? EmailUsuario => _sessao.EmailUsuario;

    public bool PossuiPermissao(string permissao) => _sessao.PossuiPermissao(permissao);

    public async Task<bool> TentarRestaurarSessaoAsync()
    {
        await _sessao.CarregarAsync();

        if (_sessao.Autenticado)
        {
            return true;
        }

        if (_sessao.PossuiRefreshToken && await _api.RenovarSessaoAsync())
        {
            return true;
        }

        await _sessao.LimparAsync();
        return false;
    }

    public async Task LoginAsync(string email, string senha)
    {
        var resposta = await _api.PostAsync<TokenResponse>(
            "auth/login",
            new LoginRequest(email.Trim().ToLowerInvariant(), senha),
            autenticado: false);

        await _sessao.SalvarAsync(resposta.AccessToken, resposta.RefreshToken);

        if (!_sessao.Autenticado)
        {
            await _sessao.LimparAsync();
            throw new ApiException(401, "Token de acesso inválido.");
        }
    }

    public Task LogoutAsync() => _sessao.LimparAsync();
}
