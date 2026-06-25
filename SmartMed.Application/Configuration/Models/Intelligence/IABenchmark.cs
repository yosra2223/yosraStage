using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMed.Application.Configuration.Models.Intelligence
{

    public class IABenchmark
    {
        public int Id { get; set; }
        public string Prompt { get; set; }
        public string Response { get; set; }
        public int Score { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Source { get; set; }

        public long DurationMs { get; set; }      // ✅ utilisé en mémoire uniquement
        public int TokensUsed { get; set; }        // ✅ pas en base
    }

}