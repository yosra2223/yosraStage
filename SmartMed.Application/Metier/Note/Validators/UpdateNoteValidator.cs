using FluentValidation;
using SmartMed.Application.Metier.Note.Commands;

namespace SmartMed.Application.Metier.Note.Validators
{
    public class UpdateNoteValidator : AbstractValidator<UpdateNoteCommand>
    {
        public UpdateNoteValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("L’Id de la note doit être valide.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Le titre est obligatoire.")
                .MaximumLength(200).WithMessage("Le titre ne doit pas dépasser 200 caractères.");

            RuleFor(x => x.Note)
                .NotEmpty().WithMessage("Le contenu est obligatoire.")
                .MaximumLength(2000).WithMessage("La note ne doit pas dépasser 2000 caractères.");
        }
    }
}
