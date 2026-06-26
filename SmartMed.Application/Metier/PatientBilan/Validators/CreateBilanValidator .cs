using FluentValidation;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Validators
{
    public class CreateBilanValidator : AbstractValidator<CreateUpdateBilanDto>
    {
        public CreateBilanValidator()
        {
            RuleFor(x => x.IdPatient)
                .GreaterThan(0).WithMessage("IdPatient est obligatoire.");

            RuleFor(x => x.IdMedecin)
                .GreaterThan(0).WithMessage("IdMedecin est obligatoire.");

            RuleFor(x => x.IdConsultation)
                .GreaterThan(0).WithMessage("IdConsultation est obligatoire.");

            RuleFor(x => x.NomPatient)
                .NotEmpty().MaximumLength(200);

            RuleFor(x => x.NomMedecin)
                .NotEmpty().MaximumLength(200);

            RuleFor(x => x.DateBilan)
                .LessThanOrEqualTo(DateTime.Now.AddDays(1))
                .WithMessage("La date du bilan ne peut pas être dans le futur.");

        }
    }
}
