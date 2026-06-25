using FluentValidation;
using SmartMed.Application.Metier.Cabinets.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Validators
{
    public class UpdateCabinetCommandValidator : AbstractValidator<UpdateCabinetCommand>
    {
        public UpdateCabinetCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("L'ID est obligatoire.");
        
        }
    }

}
