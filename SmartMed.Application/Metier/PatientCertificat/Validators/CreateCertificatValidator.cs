using FluentValidation;
using SmartMed.Application.Metier.PatientCertificat.DTOs;



public class CreateCertificatValidator : AbstractValidator<CreateCertificatDto>
{
    public CreateCertificatValidator()
    {
        RuleFor(x => x.IdPatient).GreaterThan(0)
            .WithMessage("IdPatient doit être > 0");

        RuleFor(x => x.IdMedecin).GreaterThan(0)
            .WithMessage("IdMedecin doit être > 0");

        RuleFor(x => x.NomPatient).NotEmpty().MaximumLength(500);
        RuleFor(x => x.NomMedecin).NotEmpty().MaximumLength(500);
        RuleFor(x => x.TypeCertificat).NotEmpty().MaximumLength(500);
        RuleFor(x => x.DocumentPath).NotEmpty().MaximumLength(1000);
    }
}

