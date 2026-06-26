using FluentValidation;
using SmartMed.Application.Metier.Medicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Validators
{

        public class CreateUpdateGeneralMedicamentValidator : AbstractValidator<CreateUpdateGeneralMedicamentDto>
        {
            public CreateUpdateGeneralMedicamentValidator()
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithMessage("Le nom du médicament est obligatoire.")
                    .MaximumLength(200).WithMessage("Le nom du médicament ne doit pas dépasser 200 caractères.");

                RuleFor(x => x.IdType)
                    .GreaterThan(0).WithMessage("Le type de médicament est obligatoire.");

                RuleFor(x => x.Qte)
                    .GreaterThanOrEqualTo(0).WithMessage("La quantité doit être positive ou nulle.");

                RuleFor(x => x.IdUnit)
                    .GreaterThan(0).WithMessage("L’unité est obligatoire.");

                RuleFor(x => x.IdCabinet)
                    .NotNull().WithMessage("Le médicament doit être rattaché à un cabinet.");
            }
        }
    

}
