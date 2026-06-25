using System;

namespace SmartMed.Application.Metier.HistoriqueMedical.DTOs
{
    public class HistoriqueMedicalDto
    {
        public int Id { get; set; }

        public string IdPatient { get; set; }
        public string IdConsultation { get; set; }
        public string IdMedecin { get; set; }

        public string? AntecedentsMedicaux { get; set; }
        public string? AntecedentsChirurgicaux { get; set; }
        public string?   TraitementsChroniques { get; set; }
        public string? AllergiesConnues { get; set; }

        public string? HabitudesDeVie { get; set; }
        public string? ContexteFamilial { get; set; }
        public string? ContexteSocial { get; set; }

        public string? TagsHistorique { get; set; }
        public string? ScoreComplexite { get; set; }
        public string? CommentaireMedecin { get; set; }

        public DateTime DateSaisie { get; set; }
    }
}
