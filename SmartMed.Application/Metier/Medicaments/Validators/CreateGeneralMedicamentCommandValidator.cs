using FluentValidation;
using SmartMed.Application.Metier.Medicaments.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Validators
{

        public class CreateGeneralMedicamentCommandValidator : AbstractValidator<CreateGeneralMedicamentCommand>
        {
            public CreateGeneralMedicamentCommandValidator()
            {
                RuleFor(x => x.Dto)
                    .NotNull().WithMessage("Les données du médicament sont obligatoires.")
                    .SetValidator(new CreateUpdateGeneralMedicamentValidator());
            }
        }
    

}
