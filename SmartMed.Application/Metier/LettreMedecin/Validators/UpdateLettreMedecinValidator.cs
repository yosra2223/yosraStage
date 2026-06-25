using FluentValidation;
using SmartMed.Application.Metier.LettreMedecin.DTOs;


namespace SmartMed.Application.Metier.LettreMedecin.Validators
{
    public class UpdateLettreMedecinValidator : AbstractValidator<LettreMedecinDto>
    {
        public UpdateLettreMedecinValidator()
        {
            RuleFor(x => x.Objet).MaximumLength(250).When(x => x.Objet != null);
            RuleFor(x => x.Contenu).MinimumLength(10).When(x => x.Contenu != null);
            RuleFor(x => x.DocumentPath).MaximumLength(500).When(x => x.DocumentPath != null);
        }
    }
}
