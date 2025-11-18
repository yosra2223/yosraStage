using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SmartMed.Application.AI.Runner
{
    /// <summary>
    /// Client Gemini compatible avec SmartMedEngine.
    /// Implémente IStructuredResponder pour injection dynamique.
    /// </summary>
    public class GeminiClient : IStructuredResponder
    {
        private readonly GeminiOptions _config;
        private readonly HttpClient _httpClient;
        private readonly ILogger<GeminiClient> _logger;

        public GeminiClient(HttpClient httpClient, IOptions<GeminiOptions> config, ILogger<GeminiClient> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _config = config.Value;
            _logger = logger;
            _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);
        }

        public async Task<string> GetResponseAsync(string prompt)
        {
            var raw = await GetRawResponseAsync(prompt);
            return ExtractGeminiText(raw);
        }

        public async Task<string> GetRawResponseAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("⚠️ Prompt vide, requête ignorée.");
                return "{\"error\": \"Prompt vide.\"}";
            }

            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogDebug("📤 Envoi Gemini : {Payload}", json);

            try
            {
                var url = $"{_config.BaseUrl}?key={_config.ApiKey}";
                var response = await _httpClient.PostAsync(url, content);

                _logger.LogInformation("🌐 Requête Gemini envoyée à : {Url}", url);
                _logger.LogInformation("📊 Statut HTTP : {StatusCode}", response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("⚠️ Réponse Gemini non réussie : {Body}", errorBody);
                    return $"{{\"error\": \"HTTP {response.StatusCode}\"}}";
                }

                var raw = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("📦 Réponse brute reçue de Gemini.");
                return raw;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "❌ Erreur HTTP Gemini");
                return $"{{\"error\": \"{httpEx.Message}\"}}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur inattendue Gemini");
                return $"{{\"error\": \"{ex.Message}\"}}";
            }
        }

        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var sw = Stopwatch.StartNew();
            var raw = await GetRawResponseAsync(prompt);
            sw.Stop();

            var parsed = ExtractGeminiText(raw);

            return new IAResponseRecord
            {
                Prompt = prompt,
                Response = parsed,
                Engine = "Gemini",
                TokensUsed = EstimateTokens(parsed),
                ElapsedMs = sw.ElapsedMilliseconds,
                StartedAt = DateTime.UtcNow.AddMilliseconds(-sw.ElapsedMilliseconds),
                CompletedAt = DateTime.UtcNow
            };
        }

        private string ExtractGeminiText(string rawJson)
        {
            // 🔒 Vérification préventive d'erreur JSON
            if (string.IsNullOrWhiteSpace(rawJson) || rawJson.Contains("\"error\""))
            {
                _logger.LogWarning("⚠️ Réponse Gemini contient une erreur ou est vide : {Json}", rawJson);
                return "⚠️ Réponse vide ou non structurée.";
            }

            try
            {
                // 🔧 Nettoyage minimal sans double échappement
                var cleaned = rawJson.Replace("\r", "").Replace("\n", "");

                using var doc = JsonDocument.Parse(cleaned);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.ValueKind == JsonValueKind.Array &&
                    candidates.GetArrayLength() > 0)
                {
                    var first = candidates[0];

                    if (first.TryGetProperty("content", out var content) &&
                        content.TryGetProperty("parts", out var parts) &&
                        parts.ValueKind == JsonValueKind.Array &&
                        parts.GetArrayLength() > 0 &&
                        parts[0].TryGetProperty("text", out var text))
                    {
                        var result = text.GetString();
                        return string.IsNullOrWhiteSpace(result)
                            ? "⚠️ Réponse vide ou non structurée."
                            : result;
                    }
                }

                _logger.LogWarning("⚠️ Réponse Gemini sans contenu exploitable : {Json}", rawJson);
                return "⚠️ Réponse vide ou non structurée.";
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "❌ Erreur de parsing JSON Gemini");
                return "⚠️ Erreur de parsing Gemini.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur inattendue dans ExtractGeminiText");
                return "⚠️ Erreur de parsing Gemini.";
            }
        }


        private static int EstimateTokens(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? 0 : text.Length / 4;
        }
    }
}
