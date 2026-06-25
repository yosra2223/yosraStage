using FluentValidation;
using SmartMed.Application.Metier.Chat.Commands;

namespace SmartMedIA.Application.Metier.Chat.Validators
{
    public class BlockMedecinValidator : AbstractValidator<BlockMedecinCommand>
    {
        public BlockMedecinValidator()
        {
            RuleFor(x => x.IdMedecinSource)
                .GreaterThan(0).WithMessage("Médecin source invalide.");

            RuleFor(x => x.IdMedecinTarget)
                .GreaterThan(0).WithMessage("Médecin cible invalide.");

            RuleFor(x => x.Motif)
                .MaximumLength(256).WithMessage("Le motif est trop long (256 caractères max).");
        }
    }
}
