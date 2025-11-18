using Microsoft.Extensions.DependencyInjection;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Responders;
using SmartMed.Application.AI.Runner;
using SmartMed.Infrastructure.AI;
using SmartMed.Infrastructure.AI.Selectors;

namespace SmartMed.Infrastructure
{
    /// <summary>
    /// Enregistre les services de la couche Infrastructure liés aux moteurs IA.
    /// </summary>
    public static class InfrastructureServiceRegistration
    {
        public static void AddSmartMedInfrastructure(this IServiceCollection services)
        {
            // Sélecteur dynamique de moteur IA
            services.AddScoped<IStructuredResponderSelector, StructuredResponderSelector>();
            services.AddScoped<OllamaResponder>();
            services.AddHttpClient<OllamaResponder>();
            services.AddScoped<StructuredResponder>();
            services.AddTransient<GeminiClient>();
        }
    }
}
