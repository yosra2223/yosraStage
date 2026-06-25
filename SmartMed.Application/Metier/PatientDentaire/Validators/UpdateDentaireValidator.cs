using FluentValidation;
using SmartMed.Application.Metier.PatientDentaire.DTOs;

namespace SmartMed.Application.Metier.PatientDentaire.Validators
{
    public class UpdateDentaireValidator : AbstractValidator<UpdateDentaireDto>
    {
        public UpdateDentaireValidator()
        {
            RuleFor(x => x.ScoreDouleur).MaximumLength(50);
            RuleFor(x => x.ScoreUrgence).MaximumLength(50);
            RuleFor(x => x.ScoreMobilite).MaximumLength(50);
            RuleFor(x => x.ScoreSaignement).MaximumLength(50);

            RuleFor(x => x.DescriptionActe).MaximumLength(1000);
            RuleFor(x => x.Complications).MaximumLength(500);
            RuleFor(x => x.RecommandationsSuivi).MaximumLength(500);

            RuleFor(x => x.TagsDentaire).MaximumLength(200);
            RuleFor(x => x.CommentaireMedecin).MaximumLength(500);
        }
    }
}
