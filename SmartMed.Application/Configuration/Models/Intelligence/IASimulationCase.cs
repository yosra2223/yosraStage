namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IASimulationCase
    {
        public int CaseId { get; set; }                  // Clé primaire

        public string Title { get; set; }                // Titre du cas (e.g. "Fièvre persistante chez enfant")
        public string Symptoms { get; set; }             // Symptômes décrits
        public string ExpectedDiagnosis { get; set; }    // Diagnostic attendu pour validation
        public string DifficultyLevel { get; set; }      // e.g. "Facile", "Modéré", "Complexe"
        public string CreatedBy { get; set; }            // Auteur ou source du cas
        public DateTime CreatedAt { get; set; }          // Date de création
    }
}
