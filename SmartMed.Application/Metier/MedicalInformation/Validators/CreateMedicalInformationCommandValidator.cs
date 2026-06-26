using FluentValidation;
using SmartMed.Application.Metier.MedicalInformation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Validators
{
 
        /// <summary>
        /// Validator pour la commande de création d’une information médicale.
        /// </summary>
        public class CreateMedicalInformationCommandValidator : AbstractValidator<CreateMedicalInformationCommand>
        {
            public CreateMedicalInformationCommandValidator()
            {
                RuleFor(x => x.Label)
                    .NotEmpty().WithMessage("Le libellé est obligatoire.")
                    .MaximumLength(200).WithMessage("Le libellé ne doit pas dépasser 200 caractères.");

                RuleFor(x => x.IdCabinet)
                    .GreaterThan(0).WithMessage("Un cabinet valide doit être spécifié.");
            }
        }
    

}
