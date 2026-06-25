using FluentValidation;
using SmartMed.Application.Metier.Chat.Commands;

namespace SmartMedIA.Application.Metier.Chat.Validators
{
    public class MarkMessageReadValidator : AbstractValidator<MarkMessageReadCommand>
    {
        public MarkMessageReadValidator()
        {
            RuleFor(x => x.IdMessage)
                .GreaterThan(0).WithMessage("Message invalide.");

            RuleFor(x => x.IdMedecinReader)
                .GreaterThan(0).WithMessage("Médecin lecteur invalide.");
        }
    }
}
