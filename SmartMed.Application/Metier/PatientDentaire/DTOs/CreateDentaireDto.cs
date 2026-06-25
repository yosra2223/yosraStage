namespace SmartMed.Application.Metier.PatientDentaire.DTOs
{
    public record CreateDentaireDto(
        int IdConsultation,
        int IdPatient,
        int IdMedecin,
        string TypeActeDentaire,
        string DentCible,
        string LocalisationDentaire,
        string SurfaceDentaire,
        string EtatDentaire,
        string ScoreDouleur,
        string ScoreUrgence,
        string ScoreMobilite,
        string ScoreSaignement,
        string DescriptionActe,
        string Complications,
        string RecommandationsSuivi,
        DateTime DateActe,
        string DocumentPath,
        string TagsDentaire,
        string CommentaireMedecin
    );
}
