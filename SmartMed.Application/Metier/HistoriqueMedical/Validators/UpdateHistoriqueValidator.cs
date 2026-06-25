using FluentValidation;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Validators
{
    public class UpdateHistoriqueValidator : AbstractValidator<UpdateHistoriqueCommand>
    {
        public UpdateHistoriqueValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}