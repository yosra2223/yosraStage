using System.ComponentModel.DataAnnotations;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAPrompt
    {
        public int PromptId { get; set; }               // Clé primaire

        public Guid SessionId { get; set; }             // vers IASession
        public int ModelId { get; set; }                // vers IAModel

        public string PromptText { get; set; }

        [Required]// 🧠 Contenu du prompt envoyé à l’IA
        public string PromptType { get; set; }          // "Diagnostic", "Simulation", "Audit", "Correction"

        public DateTime CreatedAt { get; set; }         // Date de création
        public string Content { get; set; }
    }
}
