using FluentValidation;
using SmartMed.Application.Metier.Medicaments.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Validators
{
 
        public class UpdateGeneralMedicamentCommandValidator : AbstractValidator<UpdateGeneralMedicamentCommand>
        {
            public UpdateGeneralMedicamentCommandValidator()
            {
                RuleFor(x => x.Id)
                    .GreaterThan(0).WithMessage("L’identifiant du médicament doit être valide.");

                RuleFor(x => x.Dto)
                    .NotNull().WithMessage("Les données de mise à jour sont obligatoires.")
                    .SetValidator(new CreateUpdateGeneralMedicamentValidator());
            }
        }
    

}
