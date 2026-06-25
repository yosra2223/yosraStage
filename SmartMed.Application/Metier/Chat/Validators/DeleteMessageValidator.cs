using FluentValidation;
using SmartMed.Application.Metier.Chat.Commands;

namespace SmartMedIA.Application.Metier.Chat.Validators
{
    public class DeleteMessageValidator : AbstractValidator<DeleteMessageBySourceCommand>
    {
        public DeleteMessageValidator()
        {
            RuleFor(x => x.IdMessage)
                .GreaterThan(0).WithMessage("Message invalide.");

            RuleFor(x => x.IdMedecinSource)
                .GreaterThan(0).WithMessage("Médecin source invalide.");
        }
    }

    public class DeleteMessageByDestValidator : AbstractValidator<DeleteMessageByDestCommand>
    {
        public DeleteMessageByDestValidator()
        {
            RuleFor(x => x.IdMessage)
                .GreaterThan(0).WithMessage("Message invalide.");

            RuleFor(x => x.IdMedecinDest)
                .GreaterThan(0).WithMessage("Médecin destinataire invalide.");
        }
    }
}
