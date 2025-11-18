using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.AI.Synchronisation;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using System.Text.Json;

namespace SmartMed.Application.AI.Orchestration
{
    public class IAResponseProcessor
    {
        private readonly IDbContextFactory<SmartMedIA_IntelligenceContext> _dbFactory;
        private readonly ILogger<IAResponseProcessor> _logger;

        public IAResponseProcessor(IDbContextFactory<SmartMedIA_IntelligenceContext> dbFactory, ILogger<IAResponseProcessor> logger)
        {
            _dbFactory = dbFactory;
            _logger = logger;
        }

        public async Task<int> TraiterAsync(IAResponseContext ctx)
        {
            var now = DateTime.Now;
            var score = ctx.Response?.Length / 10 ?? 0;
            var maturite = score >= 80 ? "Avancée" : score >= 50 ? "Intermédiaire" : "Faible";
            var recommandation = ctx.Response.Contains("repos") ? "Repos conseillé" :
                                 ctx.Response.Contains("urgence") ? "Consulter un médecin" :
                                 "Suivi médical recommandé";
            var bonus = recommandation?.Length > 50 ? 10 : 5;
            var confidence = Math.Clamp((score * 0.7f + bonus * 0.3f) / 100f, 0f, 1f);
            await using var db = _dbFactory.CreateDbContext();

            var vecteur = CalculerVecteur($"{ctx.Prompt} {ctx.Response}");


            //  Cas médical
            var cas = new IAMedicalCase
            {
                Nom = ctx.ModelName,                                
                Symptomes = ctx.Prompt,                             
                Diagnostic = ctx.Response,                          
                Recommandation = recommandation,                    
                Valide = !string.IsNullOrWhiteSpace(ctx.Response),  
                Prompt = ctx.Prompt,                                
                ReponseIA = ctx.Response,                           
                Engine = ctx.Source,                           
                Timestamp = DateTime.Now,                       
                EmbeddingVector = vecteur.ToList()

            };

            db.IA_MedicalCases.Add(cas);

            //  Benchmark
            db.IA_Benchmarks.Add(new IABenchmark
            {
                Prompt = ctx.Prompt,
                Response = ctx.Response,
                Score = score,
                CreatedAt = now,
                Source = ctx.Source,
                TokensUsed =  ctx.TokensUsed,

            });
    
        //  Audit
        db.IA_AuditLogs.Add(new IAAuditLog
            {
                TableName = "IAMedicalCases",                         
                Type = "Insert",                                   
                DateTime = now,                                     
                PrimaryKey = $"Case-{cas.Id}",                      
                NewValues = $"Score={score}, Maturité={maturite}, Reco={recommandation}",
                Prompt = ctx.Prompt,                                      
                RawResponse = cas.Diagnostic ?? "",                   
                Engine = ctx.Source
            });

            //  Apprentissage
            db.IA_LearningEvents.Add(new IALearningEvent
            {
                InputData = ctx.Prompt,
                OutputData = ctx.Response,
                Confidence = confidence,
                Type = "Diagnostic",
                CreatedAt = now,
                Source = ctx.Source
            });

            //  Simulation
            var model = await db.IA_Models.FirstOrDefaultAsync(m => m.Name == ctx.ModelName);
            if (model != null)
            {
                db.IA_SimulationRuns.Add(IASimulationRun.Create(
                    caseId: cas.Id,
                    modelId: model.ModelId,
                    prompt: ctx.Prompt,
                    response: ctx.Response,
                    score: score,
                    passed: score >= 60,
                    versionTag: ctx.VersionTag,
                    engine: ctx.Source
                ));
            }

            //  Session + Prompt + Response
            var session = new IASession
            {
                SessionId = Guid.NewGuid(),
                UserReference = ctx.UserReference,
                StartedAt = now,
                Context = "Diagnostic"
            };
            db.IA_Sessions.Add(session);

            var promptEntity = new IAPrompt
            {
                SessionId = session.SessionId,
                ModelId = model?.ModelId ?? 0,
                PromptText = ctx.Prompt,
                PromptType = ctx.PromptType,
                CreatedAt = now,
                Content = ctx.Prompt
            };
            db.IA_Prompts.Add(promptEntity);

            var responseEntity = new IAResponse
            {
                PromptId = promptEntity.PromptId,
                ResponseText = ctx.Response,
                TokensUsed = ctx.Response?.Length / 4 ?? 0,
                LatencyMs = 0,
                Confidence = confidence,
                GeneratedAt = now,
                Content = ctx.Response,
                CreatedAt = now
            };
            db.IA_Responses.Add(responseEntity);

            db.IA_TokenUsage.Add(new IATokenUsage
            {
                ResponseId = responseEntity.ResponseId,
                PromptTokens = ctx.Prompt.Length / 4,
                ResponseTokens = ctx.Response.Length / 4
            });

            //  Archivage JSON
            db.IA_StorageRegistry.Add(new IAStorageRegistry
            {
                EntityType = "MedicalCase",
                EntityId = cas.Id,
                SerializedJson = JsonSerializer.Serialize(ctx),
                StoredAt = now,
                IsLegacy = false
            });

            await db.SaveChangesAsync();
            _logger.LogInformation("✅ Cas IA traité et synchronisé : {Id}", cas.Id);
            return cas.Id;
        }

        public List<float> CalculerVecteur(string texte)
        {
            var tokens = texte.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var vecteur = new float[128];

            foreach (var token in tokens)
            {
                var hash = token.GetHashCode();
                var index = Math.Abs(hash % vecteur.Length);
                vecteur[index] += 1;
            }

            var norme = MathF.Sqrt(vecteur.Sum(v => v * v));
            if (norme > 0)
            {
                for (int i = 0; i < vecteur.Length; i++)
                    vecteur[i] /= norme;
            }

            return vecteur.ToList(); 
        }

    }

}
