using FluentValidation;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Validators
{
    public class UpdateMedicamentDtoValidator : AbstractValidator<UpdateMedicamentDto>
    {
        public UpdateMedicamentDtoValidator()
        {
            RuleFor(x => x.Dosage).NotEmpty().MaximumLength(500);
            RuleFor(x => x.Frequence).NotEmpty().MaximumLength(500);
            RuleFor(x => x.Duree).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Commentaire).MaximumLength(500);
        }
    }
}
