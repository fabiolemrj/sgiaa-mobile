using System.Globalization;

namespace SGIAA.Mobile.ViewModels;

internal static class FiltroTexto
{
    private static readonly CompareInfo Comparador = CultureInfo.GetCultureInfo("pt-BR").CompareInfo;

    public static bool Contem(string? texto, string? termo)
    {
        if (string.IsNullOrWhiteSpace(termo))
        {
            return true;
        }

        return !string.IsNullOrWhiteSpace(texto) &&
               Comparador.IndexOf(texto, termo.Trim(), CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    }
}
