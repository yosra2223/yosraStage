using FluentValidation;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Validators
{
    public class CreateTypeMedicamentCommandValidator : AbstractValidator<CreateTypeMedicamentCommand>
    {
        public CreateTypeMedicamentCommandValidator()
        {
            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Le nom du type de médicament est obligatoire.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("La description est obligatoire.");

            RuleFor(x => x.IdCabinet)
                .NotNull().WithMessage("Le cabinet est obligatoire.");
        }
    }
}
