using FluentValidation;
using SmartMed.Application.Metier.RendezVous.Commands;

namespace SmartMed.Application.Metier.RendezVous.Validators
{
    public class CreateRendezVousCommandValidator : AbstractValidator<CreateRendezVousCommand>
    {
        public CreateRendezVousCommandValidator()
        {
            RuleFor(x => x.IdPatient).GreaterThan(0);
            RuleFor(x => x.IdCabinet).GreaterThan(0);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate)
                .WithMessage("La date de fin doit être postérieure à la date de début.");
        }
    }

    public class UpdateRendezVousCommandValidator : AbstractValidator<UpdateRendezVousCommand>
    {
        public UpdateRendezVousCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
        }
    }

    public class CancelRendezVousCommandValidator : AbstractValidator<CancelRendezVousCommand>
    {
        public CancelRendezVousCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
