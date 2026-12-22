using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.Services;

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message) : base(message) => StatusCode = statusCode;
}

public class SessaoExpiradaException : Exception
{
}

/// <summary>
/// Cliente HTTP centralizado: Bearer token, tratamento de erros, expiração de sessão e
/// renovação automática via refresh token (deslogando quando a renovação não é possível).
/// </summary>
public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly SessaoStore _sessao;
    private readonly SemaphoreSlim _renovacaoLock = new(1, 1);

    public event Action? SessaoExpirada;

    public ApiClient(HttpClient http, SessaoStore sessao)
    {
        _http = http;
        _sessao = sessao;
    }

    public Task<T> GetAsync<T>(string caminho, CancellationToken ct = default)
        => EnviarComRenovacaoAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, caminho), ct);

    public Task<T> PostAsync<T>(
        string caminho,
        object? corpo = null,
        bool autenticado = true,
        CancellationToken ct = default)
        => autenticado
            ? EnviarComRenovacaoAsync<T>(() => CriarPost(caminho, corpo), ct)
            : EnviarAnonimoAsync<T>(() => CriarPost(caminho, corpo), ct);

    public Task PostAsync(
        string caminho,
        object? corpo = null,
        bool autenticado = true,
        CancellationToken ct = default)
        => autenticado
            ? EnviarComRenovacaoSemConteudoAsync(() => CriarPost(caminho, corpo), ct)
            : EnviarAnonimoSemConteudoAsync(() => CriarPost(caminho, corpo), ct);

    /// <summary>
    /// Tenta renovar a sessão com o refresh token armazenado.
    /// Retorna false quando não há refresh token ou quando ele é recusado pela API.
    /// </summary>
    public Task<bool> RenovarSessaoAsync(CancellationToken ct = default)
        => RenovarSessaoAsync(_sessao.AccessToken, ct);

    private async Task<bool> RenovarSessaoAsync(string? tokenAnterior, CancellationToken ct)
    {
        await _renovacaoLock.WaitAsync(ct);
        try
        {
            if (!string.IsNullOrEmpty(tokenAnterior)
                && _sessao.AccessToken != tokenAnterior
                && _sessao.Autenticado)
            {
                return true;
            }

            var refreshToken = _sessao.RefreshToken;
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return false;
            }

            try
            {
                var resposta = await EnviarAnonimoAsync<TokenResponse>(
                    () => CriarPost("auth/refresh", new RefreshRequest(refreshToken)),
                    ct);

                if (string.IsNullOrWhiteSpace(resposta?.AccessToken)
                    || string.IsNullOrWhiteSpace(resposta.RefreshToken))
                {
                    return false;
                }

                await _sessao.SalvarAsync(resposta.AccessToken, resposta.RefreshToken);
                return _sessao.Autenticado;
            }
            catch (ApiException ex) when (ex.StatusCode == (int)HttpStatusCode.Unauthorized)
            {
                return false;
            }
        }
        finally
        {
            _renovacaoLock.Release();
        }
    }

    private async Task<T> EnviarComRenovacaoAsync<T>(
        Func<HttpRequestMessage> criarRequisicao,
        CancellationToken ct)
    {
        using var resposta = await ObterRespostaComRenovacaoAsync(criarRequisicao, ct);
        return await LerRespostaAsync<T>(resposta, ct);
    }

    private async Task EnviarComRenovacaoSemConteudoAsync(
        Func<HttpRequestMessage> criarRequisicao,
        CancellationToken ct)
    {
        using var resposta = await ObterRespostaComRenovacaoAsync(criarRequisicao, ct);
        await GarantirSucessoAsync(resposta);
    }

    private async Task<HttpResponseMessage> ObterRespostaComRenovacaoAsync(
        Func<HttpRequestMessage> criarRequisicao,
        CancellationToken ct)
    {
        await GarantirSessaoValidaAsync(ct);

        var tokenUsado = _sessao.AccessToken;
        var resposta = await EnviarHttpAsync(criarRequisicao, autenticado: true, ct);

        if (resposta.StatusCode != HttpStatusCode.Unauthorized)
        {
            return resposta;
        }

        resposta.Dispose();

        if (!await RenovarSessaoAsync(tokenUsado, ct))
        {
            await EncerrarSessaoExpiradaAsync();
        }

        var repetida = await EnviarHttpAsync(criarRequisicao, autenticado: true, ct);
        if (repetida.StatusCode == HttpStatusCode.Unauthorized)
        {
            repetida.Dispose();
            await EncerrarSessaoExpiradaAsync();
        }

        return repetida;
    }

    private async Task GarantirSessaoValidaAsync(CancellationToken ct)
    {
        if (_sessao.Autenticado)
        {
            return;
        }

        if (_sessao.PossuiRefreshToken && await RenovarSessaoAsync(_sessao.AccessToken, ct))
        {
            return;
        }

        await EncerrarSessaoExpiradaAsync();
    }

    private async Task EncerrarSessaoExpiradaAsync()
    {
        await _sessao.LimparAsync();
        SessaoExpirada?.Invoke();
        throw new SessaoExpiradaException();
    }

    private async Task<T> EnviarAnonimoAsync<T>(
        Func<HttpRequestMessage> criarRequisicao,
        CancellationToken ct)
    {
        using var resposta = await EnviarHttpAsync(criarRequisicao, autenticado: false, ct);
        return await LerRespostaAsync<T>(resposta, ct);
    }

    private async Task EnviarAnonimoSemConteudoAsync(
        Func<HttpRequestMessage> criarRequisicao,
        CancellationToken ct)
    {
        using var resposta = await EnviarHttpAsync(criarRequisicao, autenticado: false, ct);
        await GarantirSucessoAsync(resposta);
    }

    private async Task<HttpResponseMessage> EnviarHttpAsync(
        Func<HttpRequestMessage> criarRequisicao,
        bool autenticado,
        CancellationToken ct)
    {
        using var requisicao = criarRequisicao();
        AplicarAutenticacao(requisicao, autenticado);
        return await _http.SendAsync(requisicao, ct);
    }

    private static async Task<T> LerRespostaAsync<T>(
        HttpResponseMessage resposta,
        CancellationToken ct)
    {
        await GarantirSucessoAsync(resposta);

        if (resposta.StatusCode == HttpStatusCode.NoContent)
        {
            return default!;
        }

        var resultado = await resposta.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return resultado!;
    }

    private static HttpRequestMessage CriarPost(string caminho, object? corpo)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Post, caminho);
        if (corpo is not null)
        {
            requisicao.Content = JsonContent.Create(corpo, options: JsonOptions);
        }

        return requisicao;
    }

    private void AplicarAutenticacao(HttpRequestMessage requisicao, bool autenticado)
    {
        if (autenticado && _sessao.AccessToken is { Length: > 0 } token)
        {
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static async Task GarantirSucessoAsync(HttpResponseMessage resposta)
    {
        if (!resposta.IsSuccessStatusCode)
        {
            throw new ApiException((int)resposta.StatusCode, await LerMensagemErroAsync(resposta));
        }
    }

    private static async Task<string> LerMensagemErroAsync(HttpResponseMessage resposta)
    {
        try
        {
            var conteudo = await resposta.Content.ReadAsStringAsync();
            using var documento = JsonDocument.Parse(conteudo);
            var raiz = documento.RootElement;

            if (raiz.TryGetProperty("detail", out var detail) && detail.GetString() is { Length: > 0 } detalhe)
            {
                return detalhe;
            }

            if (raiz.TryGetProperty("title", out var title) && title.GetString() is { Length: > 0 } titulo)
            {
                return titulo;
            }
        }
        catch (Exception)
        {
            // Resposta sem JSON de erro padronizado.
        }

        return $"Não foi possível concluir a operação (HTTP {(int)resposta.StatusCode}).";
    }
}
