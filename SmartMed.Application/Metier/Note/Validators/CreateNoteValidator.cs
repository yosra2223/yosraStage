using FluentValidation;
using SmartMed.Application.Metier.Note.Commands;

namespace SmartMed.Application.Metier.Note.Validators
{
    public class CreateNoteValidator : AbstractValidator<CreateNoteCommand>
    {
        public CreateNoteValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Le titre est obligatoire.")
                .MaximumLength(200).WithMessage("Le titre ne doit pas dépasser 200 caractères.");

            RuleFor(x => x.Note)
                .NotEmpty().WithMessage("Le contenu de la note est obligatoire.")
                .MaximumLength(2000).WithMessage("La note ne doit pas dépasser 2000 caractères.");

            RuleFor(x => x.IdType)
                .GreaterThan(0).WithMessage("Le type de note doit être valide.");

            RuleFor(x => x.IdUser)
                .GreaterThan(0).WithMessage("L’utilisateur doit être valide.");
        }
    }
}
