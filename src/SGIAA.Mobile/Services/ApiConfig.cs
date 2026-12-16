namespace SGIAA.Mobile.Services;

/// <summary>
/// Endereço base da API por plataforma. Em produção, apontar para a URL HTTPS do backend.
/// </summary>
public static class ApiConfig
{
#if ANDROID
    // Emulador Android: 10.0.2.2 mapeia o host local da máquina de desenvolvimento.
    public const string BaseUrl = "http://10.0.2.2:5116/api/v1/";
#else
    public const string BaseUrl = "http://localhost:5116/api/v1/";
#endif
}
