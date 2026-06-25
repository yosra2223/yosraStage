using FluentValidation;
using SmartMed.Application.Metier.LettreMedecin.DTOs;

namespace SmartMed.Application.Metier.LettreMedecin.Validators
{
    public class CreateLettreMedecinValidator : AbstractValidator<LettreMedecinDto>
    {
        public CreateLettreMedecinValidator()
        {
            RuleFor(x => x.IdPatient).GreaterThan(0);
            RuleFor(x => x.IdMedecinSource).GreaterThan(0);
            RuleFor(x => x.IdMedecinDestinataire)
                .GreaterThan(0)
                .NotEqual(x => x.IdMedecinSource)
                .WithMessage("Le destinataire doit être différent du médecin source.");

            RuleFor(x => x.DateLettre).NotEmpty();
            RuleFor(x => x.Objet).NotEmpty().MaximumLength(250);
            RuleFor(x => x.Contenu).NotEmpty().MinimumLength(10);
            RuleFor(x => x.DocumentPath).MaximumLength(500).When(x => x.DocumentPath != null);
        }
    }

}