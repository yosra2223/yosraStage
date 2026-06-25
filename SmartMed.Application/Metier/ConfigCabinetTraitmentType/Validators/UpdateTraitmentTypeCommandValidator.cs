using FluentValidation;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Validators
{
    public class UpdateTraitmentTypeCommandValidator
     : AbstractValidator<UpdateTraitmentTypeCommand>
    {
        public UpdateTraitmentTypeCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Label).NotEmpty();
            RuleFor(x => x.IdCabinet).NotNull();
        }
    }
}
