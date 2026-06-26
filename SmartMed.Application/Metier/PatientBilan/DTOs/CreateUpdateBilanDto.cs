using Microsoft.AspNetCore.Http;


namespace SmartMed.Application.Metier.PatientBilan.DTOs
{
    public class CreateUpdateBilanDto
    {
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public int IdConsultation { get; set; }
        public string NomPatient { get; set; } = string.Empty;
        public string NomMedecin { get; set; } = string.Empty;
        public string TypeBilan { get; set; } = string.Empty;
        public DateTime DateBilan { get; set; }
        public string Resultat { get; set; } = string.Empty;

        // ⚠️ Correction : Document devient une simple chaîne (ex: chemin ou nom de fichier)
        public string? DocumentPath { get; set; }

        public string? NomLaboratoire { get; set; }
        public string? NumTelLaboratoire { get; set; }
    }
}
