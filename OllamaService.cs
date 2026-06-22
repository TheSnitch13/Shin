using OllamaSharp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Shiraseru.Services;

public class OllamaService
{
    private readonly OllamaApiClient _ollamaClient;
    private readonly ILogger<OllamaService> _logger;
    private const string MODELO_EMBEDDING = "nomic-embed-text";
    private const string MODELO_LLM = "llama3";

    public OllamaService(IConfiguration configuration, ILogger<OllamaService> logger)
    {
        _logger = logger;

       
        var ollamaUrl = configuration["Ollama:Url"] ?? "http://localhost:11434";

        _ollamaClient = new OllamaApiClient(new Uri(ollamaUrl));
    }

    public async Task<float[]> GenerarEmbeddingAsync(string textoLimpio)
    {
        try
        {
            _logger.LogInformation("Generando embedding para el texto con Ollama ({Modelo})...", MODELO_EMBEDDING);

            // Modelo activo en el cliente al de embeddings
            _ollamaClient.SelectedModel = MODELO_EMBEDDING;

            // Embedding de Ollama
            var respuesta = await _ollamaClient.GenerateEmbeddingsAsync(textoLimpio);

            
            float[] vectorResultante = respuesta.Select(d => (float)d).ToArray();

            _logger.LogInformation("Embedding generado con éxito. Dimensiones: {Dimensiones}", vectorResultante.Length);

            return vectorResultante;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crítico al comunicarse con Ollama para generar el embedding.");
            throw;
        }
    }

    
    /// Método para que el LLM genere la respuesta final.
    public IAsyncEnumerable<string> GenerarRespuestaChatAsync(string promptCompleto)
    {
        _ollamaClient.SelectedModel = MODELO_LLM;

        // Retorna las palabras (tiempo real) conforme el LLM las vaya pensando
        return _ollamaClient.GenerateAsync(promptCompleto);
    }
}