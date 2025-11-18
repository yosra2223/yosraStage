using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.AI.Orchestration;
using SmartMed.Application.AI.Runner;
using SmartMed.Application.AI.Synchronisation;
using SmartMed.Application.Configuration.Database;
using SmartMed.Infrastructure.AI;


namespace SmartMed.WebApi.Controllers.AI
{
    /// <summary>
    /// Contrôleur pour les services d’intelligence artificielle :
    /// analyse des symptômes, OCR médical, recommandations personnalisées, moteur IA local.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "IA")]
    public class AIController : ControllerBase
    {
 
        private readonly ILogger<AIController> _logger;
        private readonly OllamaResponder _ollama;
        private readonly GeminiClient _gemini;
        private readonly ILogger<IAResponseRetriever> _retrieverLogger;
        private readonly IDbContextFactory<SmartMedIA_IntelligenceContext> _dbFactory;
        private readonly ILogger<IAResponseProcessor> _processorLogger;
        public AIController(
                      ILogger<AIController> logger,
                      OllamaResponder ollama,
                      GeminiClient gemini,
                      ILogger<IAResponseRetriever> retrieverLogger,
                      IDbContextFactory<SmartMedIA_IntelligenceContext> dbFactory , ILogger<IAResponseProcessor> processorLogger

                  )
             {
                    _logger = logger;
                    _ollama = ollama;
                    _gemini = gemini;
                    _retrieverLogger = retrieverLogger;
                    _dbFactory = dbFactory; 
                    _processorLogger = processorLogger;
                }
   
        [HttpGet("Response-ollama")]
        public async Task<IActionResult> GetRawResponse([FromQuery] string prompt)
        {
        
            var raw = await _ollama.GetResponseAsync(prompt);
            return Ok(raw);

        }

        [HttpPost("gemini-net")]
        public async Task<IActionResult> RawGemini([FromBody] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return BadRequest("Prompt vide.");

            try
            {
                var response = await _gemini.GetResponseAsync(prompt);
                return Ok(new { prompt, model = "GeminiClient", response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur GeminiNet");
                return StatusCode(500, new { error = "Erreur Gemini brut", prompt });
            }
        }


        [HttpPost("gemini-Sync-DB")]
        public async Task<IActionResult> GeminiNetOrchestration([FromBody] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return BadRequest("Prompt vide.");

            try
            {
                // 🔍 Étape 1 : recherche enrichie dans la base
                var retriever = new IAResponseRetriever(_dbFactory, _retrieverLogger);
                var result = await retriever.ChercherReponseAvecDetailsAsync(prompt);
                _logger.LogDebug("Résultat brut : {@result}", result);

                if (result != null && !string.IsNullOrWhiteSpace(result.Diagnostic))
                {
                    _logger.LogInformation("✅ Réponse existante utilisée.");

                    return Ok(new
                    {
                        prompt,
                        model = "BaseSmartMedIA",
                        reused = true,
                        response = result.Diagnostic,
                        recommandation = result.Recommandation,
                        score = result.Score,
                        maturite = result.Maturite,
                        moteur = result.Source,
                        date = result.Timestamp,
                        specialite = result.Specialite,
                        motsMedicaux = result.MotsMedicaux,
                        similarite = result.Similarite,
                        confiance = result.Confiance,
                    });
                }

                // 🤖 Étape 2 : appel Gemini
                var response = await _gemini.GetResponseAsync(prompt);
                _logger.LogInformation("📡 Réponse Gemini reçue.");

                // 🗂️ Étape 3 : insertion complète en base
                var persister = new IAResponseProcessor(_dbFactory, _processorLogger);
                var ctx = new IAResponseContext
                {
                    Prompt = prompt,
                    Response = response,
                    ModelName = "gemini-2.5-flash",
                    VersionTag = "v1",
                    Source = "Gemini",
                    UserReference = "Mohamed"
                };

                var caseId = await persister.TraiterAsync(ctx);

                return Ok(new
                {
                    prompt,
                    model = "GeminiClient",
                    response,
                    inserted = true,
                    caseId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur GeminiNetOrchestration");
                return StatusCode(500, new { error = "Erreur moteur IA", prompt });
            }
        }

        [HttpPost("data-base-ia-response")]
        public async Task<IActionResult> DataBaseIAResponse([FromBody] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return BadRequest("Prompt vide.");

            var retriever = new IAResponseRetriever(_dbFactory, _retrieverLogger);
            var result = await retriever.ChercherReponseAvecDetailsAsync(prompt);

            if (result != null)
            {
                return Ok(new
                {
                    prompt,
                    model = "BaseSmartMedIA",
                    reused = true,
                    response = result.Diagnostic,
                    recommandation = result.Recommandation,
                    score = result.Score,
                    maturite = result.Maturite,
                    moteur = result.Source,
                    date = result.Timestamp,
                    specialite = result.Specialite,
                    motsMedicaux = result.MotsMedicaux,
                    similarite = result.Similarite,
                    confiance = result.Confiance,
                });
            }

            _logger.LogWarning("❌ Aucun cas trouvé pour le prompt : {Prompt}", prompt);
            return NotFound(new
            {
                prompt,
                reused = false,
                message = "Aucune réponse trouvée dans la base."
            });
        }

    }

}

