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
        /// Validator pour la commande de suppression ou archivage d’une information médicale.
        /// </summary>
        public class DeleteOrArchiveMedicalInformationCommandValidator : AbstractValidator<DeleteOrArchiveMedicalInformationCommand>
        {
            public DeleteOrArchiveMedicalInformationCommandValidator()
            {
                RuleFor(x => x.Id)
                    .GreaterThan(0).WithMessage("L’identifiant de l’information médicale doit être valide.");
            }
        }
    

}
