using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAResponse
    {
        public int ResponseId { get; set; }
        public int PromptId { get; set; }
        public string ResponseText { get; set; }
        public int TokensUsed { get; set; }
        public int LatencyMs { get; set; }
        public float Confidence { get; set; }
        public DateTime GeneratedAt { get; set; }

        [Required]
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}