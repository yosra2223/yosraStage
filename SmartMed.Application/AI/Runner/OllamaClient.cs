using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

using static SmartMed.Application.AI.Configuration.SmartMedEngineOptions;

namespace SmartMed.Application.AI.Runner
{
    public class OllamaClient : IStructuredResponder
    {
        private readonly OllamaOptions _config;
        private readonly ILogger<OllamaClient> _logger;
        private readonly HttpClient _httpClient;

        public OllamaClient(IOptions<OllamaOptions> config, ILogger<OllamaClient> logger)
        {
            _config = config.Value;
            _logger = logger;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds)
            };
        }

        public async Task<string> GetResponseAsync(string prompt)
        {
            var raw = await GetRawResponseAsync(prompt);
            return ExtractOllamaText(raw);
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
                model = string.IsNullOrWhiteSpace(_config.Model) ? "default" : _config.Model,
                prompt = prompt,
                stream = false,
                temperature = 0.7,
                top_k = 30,
                top_p = 0.85,
                num_predict = 100
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(_config.BaseUrl, content);
                response.EnsureSuccessStatusCode();
                var raw = await response.Content.ReadAsStringAsync();
                return raw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur brute Ollama");
                return $"{{\"error\": \"{ex.Message}\"}}";
            }
        }


        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var sw = Stopwatch.StartNew();
            var raw = await GetRawResponseAsync(prompt);
            sw.Stop();

            var parsed = ExtractOllamaText(raw);

            return new IAResponseRecord
            {
                Prompt = prompt,
                Response = parsed,
                Engine = "Ollama",
                TokensUsed = parsed.Length / 4,
                ElapsedMs = sw.ElapsedMilliseconds,
                StartedAt = DateTime.UtcNow.AddMilliseconds(-sw.ElapsedMilliseconds),
                CompletedAt = DateTime.UtcNow
            };
        }

        private string ExtractOllamaText(string rawJson)
        {
            try
            {
                using var doc = JsonDocument.Parse(rawJson);
                var root = doc.RootElement;
                var text = root.GetProperty("response").GetString();
                return string.IsNullOrWhiteSpace(text) ? "Réponse vide." : text.Trim();
            }
            catch
            {
                return "⚠️ Erreur de parsing Ollama.";
            }
        }
    }
}
