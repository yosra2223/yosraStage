using FluentValidation;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Validators
{
    public class CreateHistoriqueValidator : AbstractValidator<CreateHistoriqueCommand>
    {
        public CreateHistoriqueValidator()
        {
            RuleFor(x => x.IdPatient).GreaterThan(0);
            RuleFor(x => x.IdConsultation).GreaterThan(0);
            RuleFor(x => x.IdMedecin).GreaterThan(0);
            RuleFor(x => x.ScoreComplexite).NotEmpty();
            RuleFor(x => x.CommentaireMedecin).NotEmpty();
        }
    }
}
