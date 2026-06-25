namespace SmartMed.Application.Metier.Ordonnances.DTOs
{
    public class OrdonnanceDto
    {
        public int Id { get; set; }
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public int? IdConsultation { get; set; }
        public string? NomPatient { get; set; }
        public string? NomMedecin { get; set; }
        public DateOnly DateOrdonnance { get; set; }
        public string? Commentaire { get; set; }
        public string? DocumentPath { get; set; }
        public bool IsPortable { get; set; }
    }
}
