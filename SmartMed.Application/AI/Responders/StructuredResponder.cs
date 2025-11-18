using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using System;
using System.Threading.Tasks;

namespace SmartMed.Application.AI.Responders
{
    public class StructuredResponder : IStructuredResponder
    {
        public async Task<string> GetResponseAsync(string prompt)
        {
            // Simule une réponse IA nettoyée
            return await Task.FromResult($"Réponse IA pour : {prompt}");
        }

        public async Task<string> GetRawResponseAsync(string prompt)
        {
            // Simule une réponse brute (JSON ou stream)
            return await Task.FromResult($"{{ \"raw\": \"Réponse brute pour : {prompt}\" }}");
        }

        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            // Simule une réponse complète avec traçabilité
            return await Task.FromResult(new IAResponseRecord
            {
                Prompt = prompt,
                Response = $"Réponse IA structurée pour : {prompt}",
                RawResponse = $"{{ \"raw\": \"Réponse brute pour : {prompt}\" }}",
                CompletedAt = DateTime.UtcNow,
                ElapsedMs = 123,
                Engine = "StructuredResponder",
                VersionTag = "v1.0",
                TokensUsed = 42
            });
        }
    }
}
