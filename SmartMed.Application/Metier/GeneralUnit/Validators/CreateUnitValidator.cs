using FluentValidation;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralUnit.Validators
{
    public class CreateUnitValidator : AbstractValidator<UnitDto>
    {
        public CreateUnitValidator()
        {
            RuleFor(x => x.Unit).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(250);
            RuleFor(x => x.IdCabinet).GreaterThan(0);
        }
    }
}
