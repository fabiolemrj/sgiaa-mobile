using System.Text;
using System.Text.Json;

namespace SGIAA.Mobile.Services;

/// <summary>
/// Armazena a sessão (tokens) de forma segura e expõe as permissões do JWT.
/// O backend continua sendo a autoridade final das validações de autorização.
/// </summary>
public class SessaoStore
{
    private const string AccessTokenKey = "sgiaa.access_token";
    private const string RefreshTokenKey = "sgiaa.refresh_token";

    private string? _accessToken;
    private string? _refreshToken;
    private HashSet<string> _permissoes = new(StringComparer.Ordinal);
    private DateTime? _expiraEmUtc;
    private string? _nomeUsuario;
    private string? _emailUsuario;

    public string? AccessToken => _accessToken;

    public string? RefreshToken => _refreshToken;

    public bool PossuiRefreshToken => !string.IsNullOrWhiteSpace(_refreshToken);

    public string? NomeUsuario => _nomeUsuario;

    public string? EmailUsuario => _emailUsuario;

    public bool Autenticado => !string.IsNullOrWhiteSpace(_accessToken) && !TokenExpirado;

    public bool TokenExpirado => !_expiraEmUtc.HasValue || _expiraEmUtc.Value <= DateTime.UtcNow;

    public async Task CarregarAsync()
    {
        _accessToken = await LerAsync(AccessTokenKey);
        _refreshToken = await LerAsync(RefreshTokenKey);
        AtualizarPermissoes(_accessToken);
    }

    public async Task SalvarAsync(string accessToken, string refreshToken)
    {
        _accessToken = accessToken;
        _refreshToken = refreshToken;
        AtualizarPermissoes(accessToken);

        await GravarAsync(AccessTokenKey, accessToken);
        await GravarAsync(RefreshTokenKey, refreshToken);
    }

    public async Task LimparAsync()
    {
        _accessToken = null;
        _refreshToken = null;
        _permissoes = new HashSet<string>(StringComparer.Ordinal);
        _expiraEmUtc = null;
        _nomeUsuario = null;
        _emailUsuario = null;

        SecureStorage.Default.Remove(AccessTokenKey);
        SecureStorage.Default.Remove(RefreshTokenKey);
        await Task.CompletedTask;
    }

    public bool PossuiPermissao(string permissao) => _permissoes.Contains(permissao);

    private void AtualizarPermissoes(string? token)
    {
        _nomeUsuario = null;
        _emailUsuario = null;
        _permissoes = new HashSet<string>(StringComparer.Ordinal);
        _expiraEmUtc = null;

        if (string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        var partes = token.Split('.');
        if (partes.Length < 2)
        {
            return;
        }

        try
        {
            var payload = partes[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + ((4 - payload.Length % 4) % 4), '=');
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));

            using var documento = JsonDocument.Parse(json);
            var raiz = documento.RootElement;

            if (raiz.TryGetProperty("permissao", out var claim))
            {
                if (claim.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in claim.EnumerateArray())
                    {
                        if (item.GetString() is { Length: > 0 } permissao)
                        {
                            _permissoes.Add(permissao);
                        }
                    }
                }
                else if (claim.ValueKind == JsonValueKind.String && claim.GetString() is { Length: > 0 } unica)
                {
                    _permissoes.Add(unica);
                }
            }

            if (raiz.TryGetProperty("exp", out var exp) && exp.ValueKind == JsonValueKind.Number)
            {
                _expiraEmUtc = DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()).UtcDateTime;
            }

            if (raiz.TryGetProperty("name", out var nome) && nome.GetString() is { Length: > 0 } nomeValor)
            {
                _nomeUsuario = nomeValor;
            }
            else if (raiz.TryGetProperty("unique_name", out var uniqueName) && uniqueName.GetString() is { Length: > 0 } uniqueValor)
            {
                _nomeUsuario = uniqueValor;
            }

            if (raiz.TryGetProperty("email", out var email) && email.GetString() is { Length: > 0 } emailValor)
            {
                _emailUsuario = emailValor;
            }
        }
        catch (Exception)
        {
            // Token malformado: sessão inválida, sem permissões.
            _permissoes.Clear();
            _accessToken = null;
            _nomeUsuario = null;
            _emailUsuario = null;
        }
    }

    private static async Task<string?> LerAsync(string chave)
    {
        try
        {
            return await SecureStorage.Default.GetAsync(chave);
        }
        catch (Exception)
        {
            // Em execuções sem armazenamento seguro disponível (ex.: Windows sem pacote),
            // mantém apenas em memória.
            return null;
        }
    }

    private static async Task GravarAsync(string chave, string valor)
    {
        try
        {
            await SecureStorage.Default.SetAsync(chave, valor);
        }
        catch (Exception)
        {
            // Sem armazenamento seguro disponível: mantém apenas em memória.
        }
    }
}
