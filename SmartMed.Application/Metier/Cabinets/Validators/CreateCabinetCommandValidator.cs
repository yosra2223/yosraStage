using FluentValidation;
using SmartMed.Application.Metier.Cabinets.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Validators
{
    public class CreateCabinetCommandValidator : AbstractValidator<CreateCabinetCommand>
    {
        public CreateCabinetCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Le nom du cabinet est obligatoire.")
                .MaximumLength(250);

            RuleFor(x => x.Id_Speciality)
                .GreaterThan(0).WithMessage("La spécialité est obligatoire.");

            RuleFor(x => x.DefaultConsultationPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Le prix doit être positif.");
        }
    }


}
