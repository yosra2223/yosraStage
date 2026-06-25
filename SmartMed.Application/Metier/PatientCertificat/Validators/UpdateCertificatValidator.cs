using FluentValidation;
using SmartMed.Application.Metier.PatientCertificat.DTOs;

public class UpdateCertificatValidator : AbstractValidator<UpdateCertificatDto>
{
    public UpdateCertificatValidator()
    {
        RuleFor(x => x.TypeCertificat).NotEmpty().MaximumLength(500)
            .WithMessage("TypeCertificat invalide");

        RuleFor(x => x.DocumentPath).NotEmpty().MaximumLength(1000)
            .WithMessage("DocumentPath invalide");
    }
}

