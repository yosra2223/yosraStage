using FluentValidation;
using SmartMed.Application.Metier.Consultations.Commands;

namespace SmartMed.Application.Metier.Consultations.Validators
{
    public class UpdateConsultationCommandValidator : AbstractValidator<UpdateConsultationCommand>
    {
        public UpdateConsultationCommandValidator()
        {
            //  Identifiant obligatoire
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("L'identifiant de la consultation est requis.");

            // Date de fin > date de début
            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("La date de fin doit être postérieure à la date de début.");

            //  Durée maximale de 8 heures
            RuleFor(x => x.EndDate.Subtract(x.StartDate).TotalHours)
                .LessThanOrEqualTo(8)
                .WithMessage("La durée de la consultation ne doit pas dépasser 8 heures.");

            //  Résultat limité
            RuleFor(x => x.Result)
                .MaximumLength(500)
                .WithMessage("Le résultat ne doit pas dépasser 500 caractères.");

            //  Description limitée
            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("La description ne doit pas dépasser 1000 caractères.");
        }
    }
}
