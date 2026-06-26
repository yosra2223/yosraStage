using FluentValidation;
using SmartMed.Application.Metier.Allergies.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Validators
{
 
        public class CreateGeneralAllergyValidator : AbstractValidator<CreateGeneralAllergyCommand>
        {
            public CreateGeneralAllergyValidator()
            {
                RuleFor(x => x.Dto.Allergy)
                    .NotEmpty().WithMessage("Le nom de l’allergie est obligatoire.")
                    .MaximumLength(50).WithMessage("Le nom de l’allergie ne doit pas dépasser 50 caractères.");

                RuleFor(x => x.Dto.Description)
                    .MaximumLength(200).WithMessage("La description ne doit pas dépasser 200 caractères.");
            }
        }
    

}
