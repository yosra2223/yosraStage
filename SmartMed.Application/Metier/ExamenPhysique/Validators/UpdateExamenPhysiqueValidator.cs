using FluentValidation;
using SmartMed.Application.Metier.ExamenPhysique.Commands;

namespace SmartMed.Application.Metier.ExamenPhysique.Validators
{
    public class UpdateExamenPhysiqueValidator : AbstractValidator<UpdateExamenPhysiqueCommand>
    {
        public UpdateExamenPhysiqueValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.EtatGeneral).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ScoreGravite).NotEmpty().MaximumLength(50);
        }
    }
}
