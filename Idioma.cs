using System.Globalization;

namespace BotonesXbox;

/// <summary>Los textos del mod: en español si el sistema está en español y en inglés si no (la API no dice el idioma de los menús).</summary>
internal static class Idioma
{
    private static readonly bool s_espanol = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es";

    public static string Texto(string ingles, string espanol) => s_espanol ? espanol : ingles;
}
