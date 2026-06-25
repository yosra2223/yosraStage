using FluentValidation;
using SmartMed.Application.Metier.Chat.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Validators
{
    public class SendMessageValidator : AbstractValidator<SendMessageCommand>
    {
        public SendMessageValidator()
        {
            RuleFor(x => x.Dto.IdConversation)
                .GreaterThan(0).WithMessage("La conversation doit être valide.");

            RuleFor(x => x.Dto.IdMedecinSource)
                .GreaterThan(0).WithMessage("Médecin source invalide.");

            RuleFor(x => x.Dto.IdMedecinDest)
                .GreaterThan(0).WithMessage("Médecin destinataire invalide.");

            RuleFor(x => x.Dto.Message)
                .NotEmpty().WithMessage("Le message ne peut pas être vide.")
                .MaximumLength(2000).WithMessage("Le message est trop long (2000 caractères max).");
        }
    }
}
