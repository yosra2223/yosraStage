using FluentValidation;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Validators
{
    public class CreateMedicamentDtoValidator : AbstractValidator<CreateMedicamentDto>
    {
        public CreateMedicamentDtoValidator()
        {
            RuleFor(x => x.NomMedicament).NotEmpty().MaximumLength(1000)
                .WithMessage("Le nom du médicament est obligatoire et ne doit pas dépasser 1000 caractères.");
            RuleFor(x => x.Dosage).NotEmpty().MaximumLength(500)
                .WithMessage("Le dosage est obligatoire et ne doit pas dépasser 500 caractères.");
            RuleFor(x => x.Frequence).NotEmpty().MaximumLength(500)
                .WithMessage("La fréquence est obligatoire et ne doit pas dépasser 500 caractères.");
            RuleFor(x => x.Duree).NotEmpty().MaximumLength(1000)
                .WithMessage("La durée est obligatoire et ne doit pas dépasser 1000 caractères.");
            RuleFor(x => x.VoieAdministration).NotEmpty().MaximumLength(500)
                .WithMessage("La voie d’administration est obligatoire et ne doit pas dépasser 500 caractères.");
            RuleFor(x => x.Commentaire).MaximumLength(500)
                .WithMessage("Le commentaire ne doit pas dépasser 500 caractères.");
        }
    }
}
