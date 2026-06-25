using FluentValidation;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Validators
{
    public class CreateOrdonnanceValidator : AbstractValidator<OrdonnanceDto>
    {
        public CreateOrdonnanceValidator()
        {
            RuleFor(o => o.IdPatient).GreaterThan(0);
            RuleFor(o => o.IdMedecin).GreaterThan(0);
            RuleFor(o => o.NomPatient).NotEmpty().MaximumLength(500);
            RuleFor(o => o.NomMedecin).NotEmpty().MaximumLength(500);
            RuleFor(o => o.DateOrdonnance).NotEmpty();
            RuleFor(o => o.Commentaire).MaximumLength(2000);
            RuleFor(o => o.DocumentPath).MaximumLength(1000);
        }
    }
}
