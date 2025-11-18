namespace SmartMed.Application.AI.Models
{
    public class OllamaStreamChunk
    {
        public string Model { get; set; }

        public DateTime Created_At { get; set; }

        public OllamaMessage Message { get; set; }

        public bool Done { get; set; }

        public string Done_Reason { get; set; }

        // ✅ Ajouts pour audit et traçabilité IA
        public string Prompt { get; set; }

        public string Engine { get; set; } = "Ollama";

        public int TokensUsed { get; set; } = 0;
    }

    public class OllamaMessage
    {
        public string Role { get; set; }

        public string Content { get; set; }
    }
}
