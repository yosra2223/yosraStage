using MediatR;
using SmartMed.Application.Metier.PatientDentaire.Commands;
using SmartMed.Application.Metier.PatientDentaire.Exceptions;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;

namespace SmartMed.Application.Metier.PatientDentaire.Handlers
{
    public class UpdateDentaireHandler : IRequestHandler<UpdateDentaireCommand>
    {
        private readonly IPatientDentaireService _service;

        public UpdateDentaireHandler(IPatientDentaireService service)
        {
            _service = service;
        }

        public async Task Handle(UpdateDentaireCommand request, CancellationToken cancellationToken)
        {
            var acte = await _service.GetByIdAsync(request.Id);
            if (acte == null)
                throw new PatientDentaireException(PatientDentaireErrorCode.NotFound, $"Acte dentaire {request.Id} introuvable.");

            acte.ScoreDouleur = request.Dto.ScoreDouleur;
            acte.ScoreUrgence = request.Dto.ScoreUrgence;
            acte.ScoreMobilité = request.Dto.ScoreMobilite;
            acte.ScoreSaignement = request.Dto.ScoreSaignement;
            acte.DescriptionActe = request.Dto.DescriptionActe;
            acte.Complications = request.Dto.Complications;
            acte.RecommandationsSuivi = request.Dto.RecommandationsSuivi;
            acte.TagsDentaire = request.Dto.TagsDentaire;
            acte.CommentaireMedecin = request.Dto.CommentaireMedecin;

            await _service.UpdateAsync(acte);
        }
    }

}
