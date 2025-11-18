using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using SmartMed.Application.Configuration.Database;

namespace SmartMed.Infrastructure.AI
{
    /// <summary>
    /// Moteur IA local simulé. Répond à partir des interactions stockées dans IA_Benchmarks.
    /// Compatible avec SmartResponder, GeminiResponder, FallbackEngine.
    /// </summary>
    public class LocalModelResponder : IIntelligentResponder
    {
        private readonly SmartMedIA_IntelligenceContext _db;
        private readonly ILogger<LocalModelResponder> _logger;

        public LocalModelResponder(SmartMedIA_IntelligenceContext db, ILogger<LocalModelResponder> logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// Retourne une réponse simulée à partir des benchmarks.
        /// </summary>
        public async Task<string> GetResponseAsync(string prompt)
        {
            var raw = await GetRawResponseAsync(prompt);
            return string.IsNullOrWhiteSpace(raw)
                ? "Réponse vide."
                : raw.Trim();
        }

        /// <summary>
        /// Recherche brute dans les benchmarks.
        /// </summary>
        public async Task<string> GetRawResponseAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("❌ Prompt vide ou invalide.");
                return "❌ Prompt vide ou invalide.";
            }

            var candidates = await _db.IA_Benchmarks
                .Where(b => !string.IsNullOrWhiteSpace(b.Prompt))
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            var match = candidates.FirstOrDefault(b =>
                prompt.Contains(b.Prompt, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                _logger.LogInformation("🔍 Aucun benchmark trouvé pour le prompt : \"{Prompt}\"", prompt);
                return "Je ne suis pas encore entraîné pour cette question.";
            }

            _logger.LogInformation("✅ Réponse simulée trouvée pour le prompt : \"{Prompt}\"", prompt);
            return match.Response;
        }

        /// <summary>
        /// Retourne une réponse structurée avec traçabilité.
        /// </summary>
        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var response = await GetRawResponseAsync(prompt);
            return new IAResponseRecord
            {
                Prompt = prompt,
                Response = response,
                Engine = "LocalModel",
                TokensUsed = response.Length / 4,
                ElapsedMs = 12,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            };
        }

    }
}
