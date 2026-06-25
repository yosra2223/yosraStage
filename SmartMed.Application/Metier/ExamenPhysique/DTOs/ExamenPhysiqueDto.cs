namespace SmartMed.Application.Metier.ExamenPhysique.DTOs
{
    public class ExamenPhysiqueDto
    {
        public int Id { get; set; }
        public int IdConsultation { get; set; }
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public string EtatGeneral { get; set; }
        public string Inspection { get; set; }
        public string ExamenCardiaque { get; set; }
        public string ExamenPulmonaire { get; set; }
        public string ExamenAbdominal { get; set; }
        public string ExamenNeurologique { get; set; }
        public string ExamenLocomoteur { get; set; }
        public string ExamenORL { get; set; }
        public string ExamenDermatologique { get; set; }
        public string ExamenUroGenital { get; set; }
        public string ExamenPsychique { get; set; }
        public string ExamenGlobal { get; set; }
        public string Observations { get; set; }
        public string ScoreGravite { get; set; }
        public string Commentaire { get; set; }
        public DateTime DateCreation { get; set; }
    }
}
