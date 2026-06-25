using System;
namespace SmartMed.Application.Metier.PatientAllergie.DTOs
{
    public class CreatePatientAllergieDto {
        public int IdPatient { get; set; }
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
    public class UpdatePatientAllergieDto {
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
    public class PatientAllergieDto {
        public int Id { get; set; }
        public int IdPatient { get; set; }
        public string NomPatient { get; set; }
        public string TypeAllergie { get; set; }
        public string Substance { get; set; }
        public string Reaction { get; set; }
        public string Gravite { get; set; }
    }
}
