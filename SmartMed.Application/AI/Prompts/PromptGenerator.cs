using SmartMed.Application.AI.Configuration;
using SmartMed.Application.Configuration.Models.Intelligence;
using System.IO;
using System.Text;
using System.Text.Json;

namespace SmartMed.Application.AI.Prompts
{
    public static class PromptGenerator
    {
        public static string Generate(IAMedicalCase cas, SmartMedEngineOptions.ModelOptions model, string engine = "Unknown")
        {
            if (cas == null || model == null)
                throw new ArgumentNullException("Le cas médical ou le modèle est null.");

            var prompt = new
            {
                engine,
                model = model.Name,
                system = model.SystemPrompt,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = model.SystemPrompt
                    },
                    new
                    {
                        role = "user",
                        content = $"Nom: {cas.Nom}\nSymptômes: {cas.Symptomes}\nDiagnostic:"
                    }
                }
            };

            return JsonSerializer.Serialize(prompt, new JsonSerializerOptions { WriteIndented = false });
        }

        public static string Generate(IAMedicalCase cas, PromptConfig config)
        {
            var model = new SmartMedEngineOptions.ModelOptions
            {
                Name = config.Model,
                SystemPrompt = config.SystemPrompt,
                Stream = config.Stream,
                Temperature = config.Temperature,
                NumPredict = config.NumPredict
            };

            return Generate(cas, model, config.Engine);
        }
      
    }
}
