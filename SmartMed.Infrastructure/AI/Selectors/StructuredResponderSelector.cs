using Microsoft.Extensions.DependencyInjection;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Responders;
using SmartMed.Application.AI.Runner;
using System;

namespace SmartMed.Infrastructure.AI.Selectors
{
    /// <summary>
    /// Sélecteur dynamique de moteur IA selon le modèle demandé.
    /// </summary>
    public class StructuredResponderSelector : IStructuredResponderSelector
    {
        private readonly IServiceProvider _provider;

        public StructuredResponderSelector(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IStructuredResponder Select(string modelId)
        {
            return modelId switch
            {
                "gemini-2.5-flash" => _provider.GetRequiredService<GeminiClient>(),
                "ollama" => _provider.GetRequiredService<OllamaResponder>(),
                _ => _provider.GetRequiredService<StructuredResponder>()
            };
        }
    }
}
