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
    public class GetDentairesByMedecinHandler : IRequestHandler<GetDentairesByMedecinQuery, IEnumerable<DentaireDto>>
    {
        private readonly IPatientDentaireService _service;

        public GetDentairesByMedecinHandler(IPatientDentaireService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<DentaireDto>> Handle(GetDentairesByMedecinQuery request, CancellationToken cancellationToken)
        {
            var actes = await _service.GetByMedecinAsync(request.IdMedecin);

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
