using FluentValidation;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Validators
{
    public class UpdateOrdonnanceValidator : AbstractValidator<OrdonnanceDto>
    {
        public UpdateOrdonnanceValidator()
        {
            RuleFor(o => o.Commentaire).MaximumLength(2000);
            RuleFor(o => o.DocumentPath).MaximumLength(1000);
        }
    }
}
