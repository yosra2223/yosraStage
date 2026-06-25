using MediatR;
using SmartMed.Application.Metier.PatientDentaire.Commands;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Handlers
{
    public class CreateDentaireHandler : IRequestHandler<CreateDentaireCommand, long>
    {
        private readonly IPatientDentaireService _service;

        public CreateDentaireHandler(IPatientDentaireService service) => _service = service;

        public async Task<long> Handle(CreateDentaireCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            var acte = new GeneralPatientDentaire
            {
                IdConsultation = dto.IdConsultation,
                IdPatient = dto.IdPatient,
                IdMedecin = dto.IdMedecin,
                TypeActeDentaire = dto.TypeActeDentaire,
                DentCible = dto.DentCible,
                LocalisationDentaire = dto.LocalisationDentaire,
                SurfaceDentaire = dto.SurfaceDentaire,
                EtatDentaire = dto.EtatDentaire,
                ScoreDouleur = dto.ScoreDouleur,
                ScoreUrgence = dto.ScoreUrgence,
                ScoreMobilité = dto.ScoreMobilite,
                ScoreSaignement = dto.ScoreSaignement,
                DescriptionActe = dto.DescriptionActe,
                Complications = dto.Complications,
                RecommandationsSuivi = dto.RecommandationsSuivi,
                DateActe = DateOnly.FromDateTime(dto.DateActe),
                DocumentPath = dto.DocumentPath,
                TagsDentaire = dto.TagsDentaire,
                CommentaireMedecin = dto.CommentaireMedecin,
                DateSaisie = DateTime.Now
            };
            return await _service.CreateAsync(acte);
        }
    }

}
