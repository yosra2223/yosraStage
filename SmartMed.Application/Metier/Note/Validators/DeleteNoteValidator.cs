using FluentValidation;
using SmartMed.Application.Metier.Note.Commands;

namespace SmartMed.Application.Metier.Note.Validators
{
    public class DeleteNoteValidator : AbstractValidator<DeleteNoteCommand>
    {
        public DeleteNoteValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("L’Id de la note doit être valide.");
        }
    }
}
