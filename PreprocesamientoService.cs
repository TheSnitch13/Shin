using System.Text;
using System.Text.RegularExpressions;

namespace Shiraseru.Services;

public class PreprocesamientoService
{
    // Lista básica de palabras prohibidas
    private readonly HashSet<string> _palabrasBloqueadas = new(StringComparer.OrdinalIgnoreCase)
    {
        "juego", "película", "fútbol", "apuestas", "casino", "hackear", "crackear", "clima"
    };

   
    public (bool EsValida, string Motivo) ValidarCoherencia(string pregunta)
    {
        if (string.IsNullOrWhiteSpace(pregunta))
            return (false, "La pregunta no puede estar vacía.");

        string preguntaLimpia = pregunta.Trim();

        // Filtro 1: Longitud mínima
        if (preguntaLimpia.Length < 4)
            return (false, "La pregunta es demasiado corta para ser una consulta válida.");

        // Filtro 2: Patrones repetitivos sospechosos o spam
        if (Regex.IsMatch(preguntaLimpia, @"(.)\1{4,}"))
            return (false, "La consulta contiene caracteres repetitivos sospechosos.");

        // Filtro 3: Verificar palabras completamente fuera de contexto
        string[] palabras = preguntaLimpia.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var palabra in palabras)
        {
            var palabraLimpia = Regex.Replace(palabra, @"[^\w]", "");
            if (_palabrasBloqueadas.Contains(palabraLimpia))
            {
                return (false, "La consulta contiene términos no permitidos o fuera del contexto de soporte.");
            }
        }

        return (true, "Coherente");
    }

    public string LimpiarPregunta(string pregunta)
    {
        if (string.IsNullOrWhiteSpace(pregunta)) return string.Empty;

        // 1. Convertir a minúsculas
        string texto = pregunta.ToLower();

        // 2. Remover acentos y diéresis de forma eficiente
        texto = RemoverAcentos(texto);

        // 3. Remover caracteres especiales innecesarios, manteniendo solo letras, números y espacios básicos
        texto = Regex.Replace(texto, @"[^a-z0-0ñáéíóúü\s]", "");

        // 4. Limpiar espacios dobles o triples dejados por las remociones anteriores
        texto = Regex.Replace(texto, @"\s+", " ").Trim();

        return texto;
    }

    private static string RemoverAcentos(string texto)
    {
        string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (char c in textoNormalizado)
        {
            var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}