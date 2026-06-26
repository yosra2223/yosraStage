using FluentValidation;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Validators
{
    public class UpdatePatientAllergieCommandValidator : AbstractValidator<UpdatePatientAllergieCommand>
    {
        public UpdatePatientAllergieCommandValidator()
        {
          /*  RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("L’Id de l’allergie doit être valide.");*/

          

          
        }
    }
}
