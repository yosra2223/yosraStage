using FluentValidation;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Validators
{
    public class CreateTraitmentTypeCommandValidator
    : AbstractValidator<CreateTraitmentTypeCommand>
    {
        public CreateTraitmentTypeCommandValidator()
        {
            RuleFor(x => x.Label)
                .NotEmpty().WithMessage("Le libellé du service est obligatoire.");

            RuleFor(x => x.DefaultPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Le prix doit être positif.");

            RuleFor(x => x.IdCabinet)
                .NotNull().WithMessage("Le cabinet est obligatoire.");
        }
    }
}
