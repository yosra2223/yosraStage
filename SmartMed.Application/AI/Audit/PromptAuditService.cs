using Microsoft.Extensions.Logging;
using SmartMed.Application.AI.Models;
using System.IO;
using System.Text;
using System.Text.Json;
using SmartMed.Application.Configuration.Models.Intelligence;

namespace SmartMed.Application.AI.Audit
{
    public class PromptAuditService
    {
        private readonly string _auditPath;
        private readonly ILogger<PromptAuditService> _logger;

        public PromptAuditService(string auditPath, ILogger<PromptAuditService> logger)
        {
            _auditPath = auditPath;
            _logger = logger;
        }

        public void Archive(IAMedicalCase cas, string promptJson, string response, string engine = "Unknown")
        {
            try
            {
                var audit = new
                {
                    cas.Nom,
                    cas.Symptomes,
                    Prompt = JsonDocument.Parse(promptJson),
                    ReponseIA = response,
                    Engine = engine,
                    Timestamp = DateTime.UtcNow
                };

                var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Sanitize(cas.Nom)}.audit.json";
                var fullPath = Path.Combine(_auditPath, fileName);
                var json = JsonSerializer.Serialize(audit, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(fullPath, json, Encoding.UTF8);
                _logger.LogInformation("📁 Audit IA sauvegardé : {Path}", fullPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l’archivage du prompt IA pour le cas : {Nom}", cas.Nom);
            }
        }

        // Surcharge compatible avec IAResponseRecord
        public void Archive(IAResponseRecord record, IAMedicalCase cas)
        {
            var promptJson = JsonSerializer.Serialize(new { prompt = record.Prompt });
            Archive(cas, promptJson, record.Response, record.Engine);
        }

        private string Sanitize(string input) =>
            string.Concat(input.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
    }
}
