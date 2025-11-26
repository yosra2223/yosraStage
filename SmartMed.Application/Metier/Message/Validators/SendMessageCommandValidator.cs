using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using SmartMed.Application.Metier.Message.Commands;

namespace SmartMed.Application.Metier.Message.Validators
{
    
    public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
    {
        public SendMessageCommandValidator()
        {
            RuleFor(x => x.Message.IdExpediteur)
                .GreaterThan(0).WithMessage("L'expéditeur est obligatoire.");

            RuleFor(x => x.Message.IdDestinataire)
                .GreaterThan(0).WithMessage("Le destinataire est obligatoire.");

            RuleFor(x => x.Message.Sujet)
                .NotEmpty().WithMessage("Le sujet est obligatoire.")
                .MaximumLength(255);

            RuleFor(x => x.Message.CorpsMessage)
                .NotEmpty().WithMessage("Le corps du message est obligatoire.");
          
        }
    }

}
