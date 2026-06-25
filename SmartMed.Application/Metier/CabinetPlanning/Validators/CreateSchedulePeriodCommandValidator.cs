using FluentValidation;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Validators
{
    public class CreateSchedulePeriodCommandValidator : AbstractValidator<CreateSchedulePeriodCommand>
    {
        public CreateSchedulePeriodCommandValidator()
        {
            RuleFor(c => c.CabinetId).GreaterThan(0);
            RuleFor(c => c.StartDate).LessThanOrEqualTo(c => c.EndDate);
            RuleFor(c => c.OpenTime).LessThan(c => c.CloseTime);
        }
    }

}
