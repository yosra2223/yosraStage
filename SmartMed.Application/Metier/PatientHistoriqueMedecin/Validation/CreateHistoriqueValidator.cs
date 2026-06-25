using FluentValidation;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Validation
{
    /// <summary>
    /// Valide les données de la commande CreateHistoriqueCommand.
    /// </summary>
    public class CreateHistoriqueValidator : AbstractValidator<CreateHistoriqueCommand>
    {
        public CreateHistoriqueValidator()
        {
            // Vérifie que l'IdPatient est valide
            RuleFor(x => x.IdPatient)
                .GreaterThan(0)
                .WithMessage("L'Id du patient doit être supérieur à 0.");

            // Vérifie que l'IdMedecin est valide
            RuleFor(x => x.IdMedecin)
                .GreaterThan(0)
                .WithMessage("L'Id du médecin doit être supérieur à 0.");

            // Vérifie que la DateDebut est renseignée
            RuleFor(x => x.DateDebut)
                .NotEmpty()
                .WithMessage("La date de début est obligatoire.");

            // Vérifie que la DateFin est postérieure à la DateDebut si elle existe
            RuleFor(x => x.DateFin)
                .GreaterThan(x => x.DateDebut)
                .When(x => x.DateFin.HasValue)
                .WithMessage("La date de fin doit être postérieure à la date de début.");
        }
    }
}
