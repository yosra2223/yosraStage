using FluentValidation;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Validators
{
    public class AddDayOffCommandValidator : AbstractValidator<AddDayOffCommand>
    {
        public AddDayOffCommandValidator()
        {
            RuleFor(c => c.CabinetId).GreaterThan(0);
            RuleFor(c => c.Date).NotEmpty();
            RuleFor(c => c.Reason).NotEmpty().MaximumLength(200);
        }
    }

}
