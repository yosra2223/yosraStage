using FluentValidation;
using SmartMed.Application.Metier.PatientAllergie.Commands;

namespace SmartMed.Application.Metier.PatientAllergie.Validators
{
    public class CreatePatientAllergieCommandValidator : AbstractValidator<CreatePatientAllergieCommand>
    {
        public CreatePatientAllergieCommandValidator()
        {
            RuleFor(x => x.Dto.IdPatient).GreaterThan(0);
            RuleFor(x => x.Dto.TypeAllergie).NotEmpty();
            RuleFor(x => x.Dto.Substance).NotEmpty();
        }
    }
}
