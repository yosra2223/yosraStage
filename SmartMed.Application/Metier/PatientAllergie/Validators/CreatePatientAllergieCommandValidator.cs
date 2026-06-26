using FluentValidation;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Validators
{
    public class CreatePatientAllergieCommandValidator : AbstractValidator<CreatePatientAllergieCommand>
    {
        public CreatePatientAllergieCommandValidator()
        {
            RuleFor(x => x.Allergie)
                .NotNull().WithMessage("Les informations d’allergie sont obligatoires.")
                .SetValidator(new PatientAllergieDtoValidator());
        }
    }
}
