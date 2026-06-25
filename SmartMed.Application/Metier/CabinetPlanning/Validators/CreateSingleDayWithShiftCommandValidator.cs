using FluentValidation;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Validators
{
    public class CreateSingleDayWithShiftCommandValidator : AbstractValidator<CreateSingleDayWithShiftCommand>
    {
        public CreateSingleDayWithShiftCommandValidator()
        {
            RuleFor(c => c.CabinetId).GreaterThan(0);
            RuleFor(c => c.OpenTime).LessThan(c => c.CloseTime);
        }
    }

}
