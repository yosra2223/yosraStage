using System;

namespace SmartMed.Application.AI.Models
{
    public class IAResponseRecord
    {
        public string Prompt { get; set; }
        public string Response { get; set; }
        public string Engine { get; set; }
        public int TokensUsed { get; set; }
        public long ElapsedMs { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string RawResponse { get; set; }
        public string VersionTag { get; set; }

    }
}
