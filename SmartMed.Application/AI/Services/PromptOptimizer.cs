using SmartMed.Application.AI.Configuration;
using SmartMed.Application.Configuration.Models.Intelligence;

namespace SmartMed.Application.AI.Services
{
    public interface IPromptOptimizer
    {
        PromptConfig Optimize(IAMedicalCase cas, long latencyMs, string engine = "Unknown");
    }

    public class PromptOptimizer : IPromptOptimizer
    {
        public PromptConfig Optimize(IAMedicalCase cas, long latencyMs, string engine = "Unknown")
        {
            var isHeavy = cas.Symptomes?.Length > 300 || latencyMs > 5000;

            return engine.ToLowerInvariant() switch
            {
                "gemini" or "gemini-2.5-flash" => new PromptConfig { Model = "gemini-2.5-flash", Temperature = 0.5, Stream = false, Engine = "Gemini" },
                "ollama" or "ollama-med" => new PromptConfig { Model = "llama3", Temperature = 0.4, Stream = true, Engine = "Ollama" },
                "gemma" or "gemma:2b" => new PromptConfig { Model = "gemma:2b", Temperature = 0.3, Stream = true, Engine = "Gemma" },
                _ => throw new InvalidOperationException($"❌ Modèle IA inconnu : {engine}")
            };

        }

    }
}
