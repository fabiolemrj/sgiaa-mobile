using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.Services;

public class SistemaApiService
{
    private readonly ApiClient _api;

    public SistemaApiService(ApiClient api) => _api = api;

    public Task<SistemaInformacoes> ObterInformacoesAsync(CancellationToken ct = default)
        => _api.GetAsync<SistemaInformacoes>("sistema/informacoes", ct);
}
