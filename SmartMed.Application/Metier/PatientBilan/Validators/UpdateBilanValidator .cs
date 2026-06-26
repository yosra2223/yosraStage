using FluentValidation;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Validators
{
    public class UpdateBilanValidator : AbstractValidator<CreateUpdateBilanDto>
    {
        public UpdateBilanValidator()
        {
            Include(new CreateBilanValidator()); // réutilise les mêmes règles
        }
    }
}
