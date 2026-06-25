namespace SmartMed.Application.AI.Configuration
{
    public class PromptConfig
    {
        public string Model { get; set; }               // Nom du modèle (llama3, gemini-pro, etc.)
        public string Engine { get; set; }              // "Gemini" ou "Ollama"
        public string SystemPrompt { get; set; }        // Prompt système pour guider le comportement IA
        public int NumPredict { get; set; }             // Nombre de tokens à prédire
        public double Temperature { get; set; }         // Contrôle de la créativité
        public bool Stream { get; set; }                // Streaming activé ou non
    }
}
