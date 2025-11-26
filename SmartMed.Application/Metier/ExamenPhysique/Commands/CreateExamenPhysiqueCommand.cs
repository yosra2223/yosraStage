using MediatR;

namespace SmartMed.Application.Metier.ExamenPhysique.Commands
{
    public record CreateExamenPhysiqueCommand(
        int IdConsultation,
        int IdPatient,
        int IdMedecin,
        string EtatGeneral,
        string Inspection,
        string ExamenCardiaque,
        string ExamenPulmonaire,
        string ExamenAbdominal,
        string ExamenNeurologique,
        string ExamenLocomoteur,
        string ExamenORL,
        string ExamenDermatologique,
        string ExamenUroGenital,
        string ExamenPsychique,
        string ExamenGlobal,
        string Observations,
        string ScoreGravite,
        string Commentaire
    ) : IRequest<int>;
}
