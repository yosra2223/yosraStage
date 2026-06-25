using FluentValidation;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;

public class ReferralDtoValidator : AbstractValidator<ReferralDto>
{
    public ReferralDtoValidator()
    {
        RuleFor(x => x.IdPatient)
            .GreaterThan(0).WithMessage("L'ID du patient est obligatoire.");

        RuleFor(x => x.IdMedecinSource)
            .GreaterThan(0).WithMessage("L'ID du médecin source est obligatoire.");

        RuleFor(x => x.IdMedecinCible)
            .GreaterThan(0).WithMessage("L'ID du médecin cible est obligatoire.");

        RuleFor(x => x.Motif)
            .NotEmpty().WithMessage("Le motif est obligatoire.")
            .MaximumLength(1000);
    }
}
