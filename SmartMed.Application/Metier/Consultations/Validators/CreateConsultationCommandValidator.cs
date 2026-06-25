using FluentValidation;
using SmartMed.Application.Metier.Consultations.Commands;

namespace SmartMed.Application.Metier.Consultations.Validators
{
    public class CreateConsultationCommandValidator : AbstractValidator<CreateConsultationCommand>
    {
        public CreateConsultationCommandValidator()
        {
          

            //  Date de fin > date de début
            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("La date de fin doit être postérieure à la date de début.");

            // Durée maximale de 8 heures
            RuleFor(x => x.EndDate.Subtract(x.StartDate).TotalHours)
                .LessThanOrEqualTo(8)
                .WithMessage("La durée de la consultation ne doit pas dépasser 8 heures.");

            //  Résultat obligatoire et limité
            RuleFor(x => x.Result)
                .NotEmpty().WithMessage("Le résultat est obligatoire.")
                .MaximumLength(500).WithMessage("Le résultat ne doit pas dépasser 500 caractères.");

            // Description facultative mais limitée
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("La description ne doit pas dépasser 1000 caractères.");

            //  Jours de repos ≥ 0
            RuleFor(x => x.RestDays)
                .GreaterThanOrEqualTo(0).WithMessage("Le nombre de jours de repos doit être positif.");

            //  Identifiants obligatoires
            RuleFor(x => x.IdPatient)
                .GreaterThan(0).WithMessage("L'identifiant du patient est obligatoire et doit être supérieur à 0.");

            RuleFor(x => x.Doctor)
                .GreaterThan(0).WithMessage("L'identifiant du médecin est obligatoire et doit être supérieur à 0.");
        }
    }
}
