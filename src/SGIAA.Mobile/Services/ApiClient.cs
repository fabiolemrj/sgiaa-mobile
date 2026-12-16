using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SGIAA.Mobile.Services;

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message) : base(message) => StatusCode = statusCode;
}

public class SessaoExpiradaException : Exception
{
}

/// <summary>Cliente HTTP centralizado: Bearer token, tratamento de erros e expiração de sessão.</summary>
public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly SessaoStore _sessao;

    public event Action? SessaoExpirada;

    public ApiClient(HttpClient http, SessaoStore sessao)
    {
        _http = http;
        _sessao = sessao;
    }

    public Task<T> GetAsync<T>(string caminho, CancellationToken ct = default)
        => EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, caminho), autenticado: true, ct);

    public Task<T> PostAsync<T>(
        string caminho,
        object? corpo = null,
        bool autenticado = true,
        CancellationToken ct = default)
    {
        return EnviarAsync<T>(() => CriarPost(caminho, corpo), autenticado, ct);
    }

    public async Task PostAsync(
        string caminho,
        object? corpo = null,
        bool autenticado = true,
        CancellationToken ct = default)
    {
        using var requisicao = CriarPost(caminho, corpo);
        await EnviarSemConteudoAsync(requisicao, autenticado, ct);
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

    private async Task<T> EnviarAsync<T>(
        Func<HttpRequestMessage> criarRequisicao,
        bool autenticado,
        CancellationToken ct)
    {
        using var requisicao = criarRequisicao();
        AplicarAutenticacao(requisicao, autenticado);

        using var resposta = await _http.SendAsync(requisicao, ct);
        await GarantirSucessoAsync(resposta);

        if (resposta.StatusCode == HttpStatusCode.NoContent)
        {
            return default!;
        }

        var resultado = await resposta.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return resultado!;
    }

    private async Task EnviarSemConteudoAsync(
        HttpRequestMessage requisicao,
        bool autenticado,
        CancellationToken ct)
    {
        AplicarAutenticacao(requisicao, autenticado);

        using var resposta = await _http.SendAsync(requisicao, ct);
        await GarantirSucessoAsync(resposta);
    }

    private void AplicarAutenticacao(HttpRequestMessage requisicao, bool autenticado)
    {
        if (autenticado && _sessao.AccessToken is { Length: > 0 } token)
        {
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private async Task GarantirSucessoAsync(HttpResponseMessage resposta)
    {
        if (resposta.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _sessao.LimparAsync();
            SessaoExpirada?.Invoke();
            throw new SessaoExpiradaException();
        }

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
