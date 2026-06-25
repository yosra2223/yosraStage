using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Audit;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Prompts;
using SmartMed.Application.AI.Services;
using SmartMed.Application.Configuration.Database;
using static SmartMed.Application.AI.Configuration.SmartMedEngineOptions;

namespace SmartMed.Application.AI.Factories
{
    public class SmartMedEngineFactory
    {
        private readonly IServiceProvider _provider;

        public SmartMedEngineFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public SmartMedEngineService Create(string modelId = "default")
        {
            using var scope = _provider.CreateScope();
            var sp = scope.ServiceProvider;

            var selector = sp.GetRequiredService<IStructuredResponderSelector>();
            var responder = selector.Select(modelId); // ✅ sélection dynamique

            return new SmartMedEngineService(
                sp.GetRequiredService<IOptions<SmartMedEngineOptions>>(),
                sp.GetRequiredService<IOptions<OllamaOptions>>(),
                sp.GetRequiredService<IOptions<GeminiOptions>>(),
                sp.GetRequiredService<ILoggerFactory>(),
                sp.GetRequiredService<ILatencyMonitorService>(),
                sp.GetRequiredService<IFallbackService>(),
                sp.GetRequiredService<IPromptOptimizer>(),
                sp.GetRequiredService<PromptAuditService>(),
                sp.GetRequiredService<IDbContextFactory<SmartMedIA_IntelligenceContext>>(),
                responder,
                sp
            );
        }


    }
}
