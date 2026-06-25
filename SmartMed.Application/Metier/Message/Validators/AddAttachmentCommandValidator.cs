using FluentValidation;
using SmartMed.Application.Metier.Message.Commands;
using SmartMed.Application.Metier.Message.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Validators
{
    public class AddAttachmentCommandValidator : AbstractValidator<AddAttachmentCommand>
    {
        public class CreateAttachmentDtoValidator : AbstractValidator<CreateAttachmentDto>
        {
            public CreateAttachmentDtoValidator()
            {
                RuleFor(x => x.NomFichier)
                    .NotEmpty().When(x => x.CheminFichier != null || x.TypeFichier != null);

                RuleFor(x => x.CheminFichier)
                    .NotEmpty().When(x => x.NomFichier != null);

                RuleFor(x => x.TypeFichier)
                    .NotEmpty().When(x => x.NomFichier != null);
            }
        }

    }

}
