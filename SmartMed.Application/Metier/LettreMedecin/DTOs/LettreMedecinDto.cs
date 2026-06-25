namespace SmartMed.Application.Metier.LettreMedecin.DTOs
{
    public class LettreMedecinDto
    {

        // Patient
        public int IdPatient { get; set; }
        public string? NomPatient { get; set; }

        // Médecins
        public int IdMedecinSource { get; set; }
        public string? NomMedecinSource { get; set; }

        public int IdMedecinDestinataire { get; set; }
        public string? NomMedecinDestinataire { get; set; }

        // Lettre
        public DateOnly DateLettre { get; set; }
        public string Objet { get; set; } = string.Empty;
        public string Contenu { get; set; } = string.Empty;

        // Document (optionnel)
        public string? DocumentPath { get; set; }

        // Portabilité
        public bool? IsPortable { get; set; }
    }
}
