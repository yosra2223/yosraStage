using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SmartMed.Infrastructure.AI
{
    /// <summary>
    /// Connecteur vers le moteur IA local Ollama via /generate.
    /// Interroge le modèle configuré et retourne uniquement la réponse IA.
    /// </summary>
    public class OllamaResponder : IStructuredResponder
    {

        private readonly HttpClient _httpClient;
        private readonly SmartMedEngineOptions _config;
        private readonly ILogger<OllamaResponder> _logger;

        public OllamaResponder(HttpClient httpClient, IOptions<SmartMedEngineOptions> config, ILogger<OllamaResponder> logger)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(config.Value.Ollama.TimeoutSeconds);
            _config = config.Value;
            _logger = logger;
        }

        public async Task<string> GetResponseAsync(string prompt)
        {
            var raw = await GetRawResponseAsync(prompt);

            if (string.IsNullOrWhiteSpace(raw))
                return "Réponse vide ou non interprétable.";

            if (IsSingleJsonResponse(raw))
            {
                var result = ExtractResponseOnly(raw);
                _logger.LogInformation("✅ Réponse IA extraite (non-streamée)");
                return result;
            }

            var assembled = AssembleStreamedResponse(raw);
            _logger.LogInformation("✅ Réponse IA assemblée (streamée)");
            return string.IsNullOrWhiteSpace(assembled) ? "Réponse vide ou non interprétable." : assembled;
        }

        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var sw = Stopwatch.StartNew();
            var raw = await GetRawResponseAsync(prompt);
            sw.Stop();

            var response = IsSingleJsonResponse(raw)
                ? ExtractResponseOnly(raw)
                : AssembleStreamedResponse(raw);

            return new IAResponseRecord
            {
                Prompt = prompt,
                Response = response,
                Engine = "Ollama",
                TokensUsed = EstimateTokens(response),
                ElapsedMs = sw.ElapsedMilliseconds,
                StartedAt = DateTime.UtcNow.AddMilliseconds(-sw.ElapsedMilliseconds),
                CompletedAt = DateTime.UtcNow
            };
        }
        public async Task<string> GetRawResponseAsync(string prompt)
        {
            try
            {
                var payload = new
                {
                    model = _config.Model.Name,
                    prompt,
                    stream = _config.Model.Stream,
                    temperature = _config.Model.Temperature,
                    num_predict = _config.Model.NumPredict,
                    system = _config.Model.SystemPrompt
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_config.Ollama.BaseUrl, content);
                response.EnsureSuccessStatusCode();

                var rawText = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("📦 Réponse brute reçue du moteur IA.");
                return rawText;
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning("⏱️ Timeout du moteur IA.");
                return "⏱️ Le moteur IA a dépassé le délai de réponse. Veuillez réessayer ou simplifier le prompt.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l’appel au moteur IA.");
                return $"❌ Erreur lors de l’appel au moteur IA : {ex.Message}";
            }
        }

        private static bool IsSingleJsonResponse(string raw)
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                return doc.RootElement.TryGetProperty("response", out _);
            }
            catch
            {
                return false;
            }
        }

        private static string ExtractResponseOnly(string rawJson)
        {
            try
            {
                using var doc = JsonDocument.Parse(rawJson);
                var response = doc.RootElement.GetProperty("response").GetString();
                return string.IsNullOrWhiteSpace(response) ? "Réponse vide." : response.Trim();
            }
            catch
            {
                return "⚠️ Erreur : réponse non interprétable.";
            }
        }

        private static string AssembleStreamedResponse(string raw)
        {
            var fragments = raw.Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    try
                    {
                        var doc = JsonDocument.Parse(line);
                        return doc.RootElement.TryGetProperty("response", out var value) ? value.GetString() : null;
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToList();

            return string.Join("", fragments).Trim();
        }

        private static int EstimateTokens(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? 0 : text.Length / 4;
        }
    }
}
