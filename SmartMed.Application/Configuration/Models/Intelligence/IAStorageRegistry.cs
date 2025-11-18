namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAStorageRegistry
    {
        public int StorageId { get; set; }              // Clé primaire

        public string EntityType { get; set; }          // e.g. "MedicalCase", "IABenchmark", "PromptConfig"
        public int EntityId { get; set; }               // ID de l’entité source
        public string SerializedJson { get; set; }      // Contenu JSON compressé ou complet
        public DateTime StoredAt { get; set; }          // Date d’enregistrement
        public bool IsLegacy { get; set; }              // Pour marquer les versions obsolètes
    }
}
