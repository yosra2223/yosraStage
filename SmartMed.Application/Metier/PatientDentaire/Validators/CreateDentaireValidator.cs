using FluentValidation;
using SmartMed.Application.Metier.PatientDentaire.DTOs;

namespace SmartMed.Application.Metier.PatientDentaire.Validators
{
    public class CreateDentaireValidator : AbstractValidator<CreateDentaireDto>
    {
        public CreateDentaireValidator()
        {
            RuleFor(x => x.IdConsultation).GreaterThan(0)
                .WithMessage("IdConsultation doit être > 0");

            RuleFor(x => x.IdPatient).GreaterThan(0)
                .WithMessage("IdPatient doit être > 0");

            RuleFor(x => x.IdMedecin).GreaterThan(0)
                .WithMessage("IdMedecin doit être > 0");

            RuleFor(x => x.TypeActeDentaire).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DentCible).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LocalisationDentaire).MaximumLength(100);
            RuleFor(x => x.SurfaceDentaire).MaximumLength(100);
            RuleFor(x => x.EtatDentaire).MaximumLength(200);

            RuleFor(x => x.ScoreDouleur).MaximumLength(50);
            RuleFor(x => x.ScoreUrgence).MaximumLength(50);
            RuleFor(x => x.ScoreMobilite).MaximumLength(50);
            RuleFor(x => x.ScoreSaignement).MaximumLength(50);

            RuleFor(x => x.DescriptionActe).MaximumLength(1000);
            RuleFor(x => x.Complications).MaximumLength(500);
            RuleFor(x => x.RecommandationsSuivi).MaximumLength(500);

            RuleFor(x => x.DocumentPath).MaximumLength(1000);
            RuleFor(x => x.TagsDentaire).MaximumLength(200);
            RuleFor(x => x.CommentaireMedecin).MaximumLength(500);

            RuleFor(x => x.DateActe).NotEmpty()
                .WithMessage("La date de l’acte est obligatoire");
        }
    }
}
