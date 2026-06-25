namespace SmartMed.Application.Metier.OrdonnanceMedicament.DTOs
{
    public class MedicamentResponseDto
    {
        public int Id { get; set; }
        public int IdOrdonnance { get; set; }
        public string NomMedicament { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequence { get; set; } = string.Empty;
        public string Duree { get; set; } = string.Empty;
        public string VoieAdministration { get; set; } = string.Empty;
        public string? Commentaire { get; set; }
    }
}
