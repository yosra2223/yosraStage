using MediatR;
using SmartMed.Application.Metier.PatientDentaire.DTOs;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Application.Metier.PatientDentaire.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Handlers
{
    public class GetDentairesByConsultationHandler : IRequestHandler<GetDentairesByConsultationQuery, IEnumerable<DentaireDto>>
    {
        private readonly IPatientDentaireService _service;

        public GetDentairesByConsultationHandler(IPatientDentaireService service) => _service = service;

        public async Task<IEnumerable<DentaireDto>> Handle(GetDentairesByConsultationQuery request, CancellationToken cancellationToken)
        {
            var actes = await _service.GetByConsultationAsync(request.IdConsultation);
            return actes.Select(a => new DentaireDto(
                a.Id, a.IdConsultation, a.IdPatient, a.IdMedecin,
                a.TypeActeDentaire, a.DentCible, a.LocalisationDentaire, a.SurfaceDentaire,
                a.EtatDentaire, a.ScoreDouleur, a.ScoreUrgence, a.ScoreMobilité, a.ScoreSaignement,
                a.DescriptionActe, a.Complications, a.RecommandationsSuivi,
                a.DateActe.ToDateTime(TimeOnly.MinValue),
                a.DocumentPath, a.TagsDentaire, a.CommentaireMedecin, a.DateSaisie
            ));
        }
    }


}
