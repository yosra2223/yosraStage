using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Configuration;

namespace SmartMed.Application.AI.Validation
{
    public class SmartMedEngineValidator
    {
        private readonly SmartMedEngineOptions _options;
        private readonly ILogger<SmartMedEngineValidator> _logger;

        public SmartMedEngineValidator(IOptions<SmartMedEngineOptions> options, ILogger<SmartMedEngineValidator> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_options.Model?.Name))
                throw new InvalidOperationException("Le modèle IA est manquant.");

            _logger.LogInformation("✅ Configuration IA validée : {Model}", _options.Model.Name);
        }

    }
}
