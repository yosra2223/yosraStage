using System;


namespace SmartMed.Application.Metier.PatientBilan.DTOs
{
    public class PatientBilanDto
    {
        public int Id { get; set; }

        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public int IdConsultation { get; set; }

        public string NomPatient { get; set; }
        public string NomMedecin { get; set; }

        public string TypeBilan { get; set; }
        public DateTime DateBilan { get; set; }

        public string? Resultat { get; set; }
        public string? DocumentPath { get; set; }

        public string? NomLaboratoire { get; set; }
        public string? NumTelLaboratoire { get; set; }

        // Champs de traçabilité
        public bool IsArchived { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public DateTime? ArchivedAtUtc { get; set; }
    }
}
