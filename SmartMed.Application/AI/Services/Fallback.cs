using Microsoft.Extensions.Logging;

namespace SmartMed.Application.AI.Services
{
    public interface IFallbackService
    {
        string GetFallbackModel(string failedModel);
        bool ShouldFallback(Exception ex);
    }

    public class FallbackService : IFallbackService
    {
        private readonly ILogger<FallbackService> _logger;

        private readonly Dictionary<string, string> _fallbackMap = new()
            {
                { "llama3", "tiny-llama" },
                { "gemma3:4b", "gemma:2b" },
                { "mistral:7b", "mistral:2b" },
                { "ollama:mixtral", "ollama:llama3" }
            };

        private readonly string _defaultFallback = "gemma:2b";

        public FallbackService(ILogger<FallbackService> logger)
        {
            _logger = logger;
        }

        public bool ShouldFallback(Exception ex)
        {
            var isTimeout = ex is TimeoutException;
            var isSocket = ex.Message.Contains("SocketException", StringComparison.OrdinalIgnoreCase);
            var isHttp = ex.Message.Contains("HttpRequestException", StringComparison.OrdinalIgnoreCase);

            return isTimeout || isSocket || isHttp;
        }

        public string GetFallbackModel(string failedModel)
        {
            if (string.IsNullOrWhiteSpace(failedModel))
            {
                _logger?.LogWarning("⚠️ Modèle échoué vide ou null. Fallback par défaut : {Fallback}", _defaultFallback);
                return _defaultFallback;
            }

            var key = failedModel.ToLowerInvariant();

            if (_fallbackMap.TryGetValue(key, out var fallback))
            {
                _logger?.LogWarning("🔁 Fallback activé : {Failed} → {Fallback}", failedModel, fallback);
                return fallback;
            }

            // 🔒 Optionnel : désactiver le fallback pour certains modèles critiques
            if (key == "gemini-2.5-flash")
            {
                _logger?.LogError("❌ Aucun fallback autorisé pour : {Model}", failedModel);
                throw new InvalidOperationException($"Fallback interdit pour le modèle critique : {failedModel}");
            }

            _logger?.LogWarning("🔁 Fallback par défaut utilisé pour : {Failed} → {Fallback}", failedModel, _defaultFallback);
            return _defaultFallback;
        }

    }
}
