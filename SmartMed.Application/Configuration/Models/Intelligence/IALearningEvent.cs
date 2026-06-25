namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IALearningEvent
    {
        public int LearningId { get; set; }               // Clé primaire

        public string InputData { get; set; }             // Texte brut ou document source
        public string OutputData { get; set; }            // Résultat structuré ou extrait
        public float Confidence { get; set; }             // Score de fiabilité
        public string Type { get; set; }                  // e.g. "OCR", "Parsing", "Correction"
        public DateTime CreatedAt { get; set; }           // Date d’enregistrement
        public string Source { get; set; }                // e.g. "LocalOCR", "Gemma3", "CorrectionEngine"
    }

}
