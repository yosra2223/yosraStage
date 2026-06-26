using FluentValidation;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Validators
{
    public class PatientAllergieDtoValidator : AbstractValidator<PatientAllergieDto>
    {
        public PatientAllergieDtoValidator()
        {
            RuleFor(x => x.IdPatient)
                .GreaterThan(0).WithMessage("L’Id du patient doit être supérieur à 0.");

            RuleFor(x => x.NomPatient)
                .NotEmpty().WithMessage("Le nom du patient est obligatoire.")
                .MaximumLength(100).WithMessage("Le nom du patient ne doit pas dépasser 100 caractères.");

         

       

        }
    }
}
