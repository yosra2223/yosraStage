namespace SmartMed.Application.AI.Configuration
{
    public class SmartMedEngineOptions
    {
        public bool UseGemini { get; set; } = false; // ✅ Switch dynamique

        public OllamaOptions Ollama { get; set; } = new();
        public PathOptions Paths { get; set; } = new();
        public ModelOptions Model { get; set; } = new();

        public GeminiOptions Gemini { get; set; } = new();

        public class OllamaOptions
        {
            public string BaseUrl { get; set; }
            public string Model { get; set; }
            public long TimeoutSeconds { get; set; } = 360;
            public int NumPredict { get; set; } = 100;
            public double Temperature { get; set; } = 0.7;
            public int TopK { get; set; } = 30;
            public double TopP { get; set; } = 0.85;
            public bool Stream { get; set; } = false;
        }

        public class PathOptions
        {
            public string Prompts { get; set; }
            public string Memory { get; set; }
            public string Modelfile { get; set; }
            public string RebuildScript { get; set; }
        }

        public class ModelOptions
        {
            public string Name { get; set; }
            public string SystemPrompt { get; set; }
            public bool Stream { get; set; } = false;
            public int NumPredict { get; set; } = 300;
            public double Temperature { get; set; } = 0.7;
            public string Source { get; set; } = "local";
            public string VersionTag { get; set; } = "v0";
        }
      
       
    }
}
