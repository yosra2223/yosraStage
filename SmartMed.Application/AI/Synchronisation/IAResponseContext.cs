using System;

namespace SmartMed.Application.AI.Synchronisation
{
    public class IAResponseContext
    {
        // 🔹 Données d'entrée
        public string? Prompt { get; set; }                      // Question posée à l'IA
        public string? Response { get; set; }                    // Réponse brute reçue
        public string? ModelName { get; set; }                   // Nom du moteur IA (ex: Gemini)
        public string? VersionTag { get; set; } = "v1";          // Version du moteur ou du traitement
        public string? PromptType { get; set; } = "Diagnostic";  // Type de prompt (Audit, Simulation, etc.)
        public string? Source { get; set; } = "Gemini";          // Origine du moteur (Gemini, Ollama, etc.)
        public string? UserReference { get; set; } = "anonymous";// Utilisateur ou pilote du cas

        // 🔹 Données calculées (optionnelles)
        public int Score => string.IsNullOrWhiteSpace(Response) ? 0 : Response.Length / 10;

        public int TokensUsed => string.IsNullOrWhiteSpace(Response) ? 0 : Response.Length / 4;

        public string Recommandation =>
            string.IsNullOrWhiteSpace(Response) ? "Aucune recommandation." :
            Response.Contains("repos") ? "Repos conseillé." :
            Response.Contains("urgence") ? "Consulter un médecin en urgence." :
            "Suivi médical recommandé.";

        public string Maturite =>
            Score >= 80 ? "Avancée" :
            Score >= 50 ? "Intermédiaire" :
            "Faible";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
