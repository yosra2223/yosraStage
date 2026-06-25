using MediatR;
using SmartMed.Application.Metier.PatientDentaire.DTOs;
using SmartMed.Application.Metier.PatientDentaire.Exceptions;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Application.Metier.PatientDentaire.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Handlers
{
    public class GetDentaireByIdHandler : IRequestHandler<GetDentaireByIdQuery, DentaireDto?>
    {
        private readonly IPatientDentaireService _service;

        public GetDentaireByIdHandler(IPatientDentaireService service) => _service = service;

        public async Task<DentaireDto?> Handle(GetDentaireByIdQuery request, CancellationToken cancellationToken)
        {
            var acte = await _service.GetByIdAsync(request.Id);
            if (acte == null)
                throw new PatientDentaireException(PatientDentaireErrorCode.NotFound, $"Acte dentaire {request.Id} introuvable.");

            return new DentaireDto(
                acte.Id, acte.IdConsultation, acte.IdPatient, acte.IdMedecin,
                acte.TypeActeDentaire, acte.DentCible, acte.LocalisationDentaire, acte.SurfaceDentaire,
                acte.EtatDentaire, acte.ScoreDouleur, acte.ScoreUrgence, acte.ScoreMobilité, acte.ScoreSaignement,
                acte.DescriptionActe, acte.Complications, acte.RecommandationsSuivi,
                acte.DateActe.ToDateTime(TimeOnly.MinValue),
                acte.DocumentPath, acte.TagsDentaire, acte.CommentaireMedecin, acte.DateSaisie
            );
        }
    }

}
