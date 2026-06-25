using FluentValidation;
using SmartMed.Application.Metier.ExamenPhysique.Commands;

namespace SmartMed.Application.Metier.ExamenPhysique.Validators
{
    public class CreateExamenPhysiqueValidator : AbstractValidator<CreateExamenPhysiqueCommand>
    {
        public CreateExamenPhysiqueValidator()
        {
            RuleFor(x => x.IdConsultation).GreaterThan(0);
            RuleFor(x => x.IdPatient).GreaterThan(0);
            RuleFor(x => x.IdMedecin).GreaterThan(0);

            RuleFor(x => x.EtatGeneral).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ScoreGravite).NotEmpty().MaximumLength(50);
        }
    }
}
