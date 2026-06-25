using FluentValidation;
using SmartMed.Application.Metier.Patients.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Patients.Validators
{
    public class UpdatePatientCommandValidator : AbstractValidator<UpdatePatientCommand>
    {
        public  UpdatePatientCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("L'ID est obligatoire.");
        }
    }
}
