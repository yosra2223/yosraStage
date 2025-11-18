using Microsoft.Extensions.Logging;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using SmartMed.Application.AI.Runner;
using SmartMed.Application.Configuration.Database;
using System.Diagnostics;

namespace SmartMed.Infrastructure.AI
{
    public class SmartResponder : IIntelligentResponder, IStructuredResponder
    {
        private readonly IIntelligentResponder _external;
        private readonly IIntelligentResponder _local;
        private readonly SmartMedIA_IntelligenceContext _db;
        private readonly ILogger<SmartResponder> _logger;
        private readonly GeminiClient _gemini;
        private readonly OllamaClient _gemma;
        private readonly int _maturityThreshold = 50;
        private readonly bool _isMature;

        public SmartResponder(
            GeminiClient gemini,
            OllamaClient gemma,
            OllamaResponder external,
            LocalModelResponder local,
            SmartMedIA_IntelligenceContext db,
            ILogger<SmartResponder> logger)
        {
            _gemini = gemini;
            _gemma = gemma;
            _external = external;
            _local = local;
            _db = db;
            _logger = logger;
            _isMature = _db.IA_Benchmarks.Count() >= _maturityThreshold;
        }

        public async Task<string> GetResponseAsync(string prompt)
        {
            var record = await GetStructuredResponseAsync(prompt);
            return string.IsNullOrWhiteSpace(record.Response) ? "Réponse vide." : record.Response.Trim();
        }

        public async Task<string> GetRawResponseAsync(string prompt)
        {
            var (response, _) = await GetRawResponseWithEngineAsync(prompt);
            return response;
        }

        private async Task<(string response, string engine)> GetRawResponseWithEngineAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("⚠️ Prompt vide, fallback activé.");
                return _isMature
                    ? (await _local.GetRawResponseAsync(""), "LocalModel")
                    : (await _external.GetRawResponseAsync(""), "Ollama");
            }

            var normalized = prompt.ToLowerInvariant();

            if (normalized.Contains("gemini"))
            {
                _logger.LogInformation("✅ Gemini activé pour prompt : {Prompt}", prompt);
                return (await _gemini.GetRawResponseAsync(prompt), "Gemini");
            }

            if (normalized.Contains("gemma"))
            {
                _logger.LogInformation("✅ Gemma activé pour prompt : {Prompt}", prompt);
                return (await _gemma.GetRawResponseAsync(prompt), "Gemma");
            }

            if (normalized.Contains("ollama"))
            {
                _logger.LogInformation("✅ Ollama activé pour prompt : {Prompt}", prompt);
                return (await _external.GetRawResponseAsync(prompt), "Ollama");
            }

            if (normalized.Contains("localmodel"))
            {
                _logger.LogInformation("✅ LocalModel activé pour prompt : {Prompt}", prompt);
                return (await _local.GetRawResponseAsync(prompt), "LocalModel");
            }

            _logger.LogInformation("🔁 Routage par maturité : {IsMature}", _isMature);
            return _isMature
                ? (await _local.GetRawResponseAsync(prompt), "LocalModel")
                : (await _external.GetRawResponseAsync(prompt), "Ollama");
        }

        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var stopwatch = Stopwatch.StartNew();

            string response;
            string engineName;

            try
            {
                var result = await GetRawResponseWithEngineAsync(prompt);
                response = result.response;
                engineName = result.engine;
                _logger.LogInformation("✅ Moteur IA utilisé : {Engine}", engineName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l’appel IA");
                response = "Erreur moteur IA.";
                engineName = "Fallback";
            }

            stopwatch.Stop();

            return new IAResponseRecord
            {
                Prompt = prompt,
                Response = response,
                Engine = engineName,
                TokensUsed = response?.Length / 4 ?? 0,
                ElapsedMs = stopwatch.ElapsedMilliseconds,
                StartedAt = DateTime.UtcNow.AddMilliseconds(-stopwatch.ElapsedMilliseconds),
                CompletedAt = DateTime.UtcNow
            };
        }
    }
}
