using FluentValidation;
using SmartMed.Application.Metier.GeneralUnit.Commands;
using SmartMed.Application.Metier.GeneralUnit.DTOs;

public class UpdateUnitValidator : AbstractValidator<UnitDto>
{
    public UpdateUnitValidator()
    {
        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Le nom de l'unité est obligatoire")
            .MaximumLength(50).WithMessage("Le nom de l'unité ne doit pas dépasser 50 caractères");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("La description ne doit pas dépasser 250 caractères");

        RuleFor(x => x.IdCabinet)
            .GreaterThan(0).WithMessage("L'unité doit être rattachée à un cabinet");
    }
}
