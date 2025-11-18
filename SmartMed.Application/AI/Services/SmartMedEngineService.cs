using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Audit;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Models;
using SmartMed.Application.AI.Prompts;
//using SmartMed.Application.AI.Trainer;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using SmartMed.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using static SmartMed.Application.AI.Configuration.SmartMedEngineOptions;

namespace SmartMed.Application.AI.Services
{
    public class SmartMedEngineService : IStructuredResponder
    {
        private readonly SmartMedEngineOptions _options;
        private readonly OllamaOptions _ollamaOptions;
        private readonly GeminiOptions _geminiOptions;
        private readonly IStructuredResponder _client;
        private readonly ILogger<SmartMedEngineService> _logger;
        private readonly ILatencyMonitorService _latencyMonitor;
        private readonly IFallbackService _fallback;
        private readonly IPromptOptimizer _optimizer;
        private readonly PromptAuditService _audit;
        private readonly IDbContextFactory<SmartMedIA_IntelligenceContext> _dbFactory;
        private readonly IServiceProvider _provider;

        public SmartMedEngineService(
            IOptions<SmartMedEngineOptions> options,
            IOptions<OllamaOptions> ollamaOptions,
            IOptions<GeminiOptions> geminiOptions,
            ILoggerFactory loggerFactory,
            ILatencyMonitorService latencyMonitor,
            IFallbackService fallback,
            IPromptOptimizer optimizer,
            PromptAuditService audit,
            IDbContextFactory<SmartMedIA_IntelligenceContext> dbFactory,
            IStructuredResponder client,
            IServiceProvider provider)
        {
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _ollamaOptions = ollamaOptions?.Value ?? new OllamaOptions();
            _geminiOptions = geminiOptions?.Value ?? new GeminiOptions();
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _logger = loggerFactory.CreateLogger<SmartMedEngineService>();
            _latencyMonitor = latencyMonitor;
            _fallback = fallback;
            _optimizer = optimizer;
            _audit = audit;
            _dbFactory = dbFactory;
            _provider = provider;
        }

        public string Name => _options.Model?.Name ?? "inconnu";
        public string Source => _options.Model?.Source ?? "local";
        public string VersionTag => _options.Model?.VersionTag ?? "v0";

        public async Task<string> GetResponseAsync(string prompt)
        {
            var record = await GetStructuredResponseAsync(prompt);
            return string.IsNullOrWhiteSpace(record.Response) ? "Réponse vide." : record.Response.Trim();
        }

        public async Task<string> GetRawResponseAsync(string prompt)
        {
            var record = await GetStructuredResponseAsync(prompt);
            if (string.IsNullOrWhiteSpace(record.RawResponse))
                _logger.LogWarning("⚠️ RawResponse vide, fallback vers Response.");
            return record.RawResponse ?? record.Response;
        }

        public async Task<IAResponseRecord> GetStructuredResponseAsync(string prompt)
        {
            var stopwatch = Stopwatch.StartNew();

            var cas = new IAMedicalCase
            {
                Nom = Name,
                Symptomes = prompt,
                Diagnostic = "",
                Recommandation = "",
                Valide = false
            };

            var latency = _latencyMonitor.GetAverageLatency(Name);
            var config = _optimizer.Optimize(cas, latency, Name);
            var promptJson = PromptGenerator.Generate(cas, config);

            IAResponseRecord record;

            try
            {
                _logger.LogInformation("📡 Appel moteur IA : {Model}", config.Model);
                record = await _client.GetStructuredResponseAsync(promptJson);
            }
            catch (Exception ex) when (_fallback.ShouldFallback(ex))
            {
                var fallbackModel = _fallback.GetFallbackModel(Name);
                _logger.LogWarning("🔁 Fallback activé vers : {Model}", fallbackModel);

                var fallbackConfig = new PromptConfig
                {
                    Model = fallbackModel,
                    NumPredict = 50,
                    Temperature = 0.2,
                    Stream = true,
                    Engine = "Fallback",
                    SystemPrompt = "Tu es un moteur IA médical de secours. Réponds avec clarté."
                };

                var fallbackJson = PromptGenerator.Generate(cas, fallbackConfig);
                record = await _client.GetStructuredResponseAsync(fallbackJson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur non fallback dans GetStructuredResponseAsync");
                record = new IAResponseRecord
                {
                    Prompt = prompt,
                    Response = "Erreur moteur IA.",
                    Engine = "Erreur",
                    CompletedAt = DateTime.UtcNow,
                    ElapsedMs = stopwatch.ElapsedMilliseconds,
                    TokensUsed = 0,
                    VersionTag = VersionTag
                };
            }

            stopwatch.Stop();

            _latencyMonitor.Record(config.Model, stopwatch.ElapsedMilliseconds);
            _audit.Archive(cas, promptJson, record.Response);

            await using var db = _dbFactory.CreateDbContext();

            db.IA_Benchmarks.Add(new IABenchmark
            {
                Prompt = record.Prompt,
                Response = record.Response,
                Score = 85,
                CreatedAt = record.CompletedAt ?? DateTime.UtcNow,
                Source = record.Engine,
                DurationMs = record.ElapsedMs,
                TokensUsed = record.TokensUsed
            });

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Échec SaveChangesAsync dans GetStructuredResponseAsync");
            }

            record.ElapsedMs = stopwatch.ElapsedMilliseconds;
            record.CompletedAt ??= DateTime.UtcNow;
            record.Engine = Name;
            record.VersionTag = VersionTag;
            record.Prompt = prompt;
            return record;
        }

        public async Task<string> DiagnostiquerAsync(IAMedicalCase cas)
        {
            if (string.IsNullOrWhiteSpace(cas?.Symptomes))
            {
                _logger.LogWarning("⚠️ Symptômes manquants pour le cas médical.");
                return "⚠️ Symptômes manquants.";
            }

            var record = await _client.GetStructuredResponseAsync(cas.Symptomes);

            cas.Prompt = record.Prompt;
            cas.ReponseIA = record.Response;
            cas.Engine = record.Engine;
            cas.Timestamp = record.CompletedAt ?? DateTime.UtcNow;
            cas.Valide = !string.IsNullOrWhiteSpace(record.Response) && !record.Response.StartsWith("⚠️");

            _logger.LogInformation("✅ Réponse IA reçue : {Engine} ({Duration}ms)", record.Engine, record.ElapsedMs);

            return record.Response ?? "⚠️ Réponse IA vide.";
        }


    }
}
