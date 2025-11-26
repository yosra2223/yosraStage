using FluentValidation;
using SmartMed.Application.Metier.ConsultationPatient.DTOs;


namespace SmartMed.Application.Metier.ConsultationPatient.Validators
{
    public class ConsultationDtoValidator : AbstractValidator<CreatePatientConsultationDto>
    {
        public ConsultationDtoValidator()
        {
            RuleFor(c => c.IdPatient).GreaterThan(0).WithMessage("Le patient est obligatoire.");
            RuleFor(c => c.IdMedecin).GreaterThan(0).WithMessage("Le médecin est obligatoire.");
            RuleFor(c => c.NomPatient).NotEmpty().MaximumLength(500);
            RuleFor(c => c.NomMedecin).NotEmpty().MaximumLength(500);
            RuleFor(c => c.DateConsultation).NotEqual(default(DateOnly)).WithMessage("La date est obligatoire.");
            RuleFor(c => c.Motif).NotEmpty().MaximumLength(1000);
            RuleFor(c => c.Conclusion).NotEmpty();
        }
    }
}
