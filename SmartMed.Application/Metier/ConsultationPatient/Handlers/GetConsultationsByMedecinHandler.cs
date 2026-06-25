using MediatR;
using SmartMed.Application.Metier.ConsultationPatient.DTOs;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;
using SmartMed.Application.Metier.ConsultationPatient.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Handlers
{
    public class GetConsultationsByMedecinHandler : IRequestHandler<GetConsultationsByMedecinQuery, List<ConsultationPatientDto>>
    {
        private readonly IPatientConsultationService _service;

        public GetConsultationsByMedecinHandler(IPatientConsultationService service)
        {
            _service = service;
        }

        public async Task<List<ConsultationPatientDto>> Handle(GetConsultationsByMedecinQuery request, CancellationToken cancellationToken)
        {
            var consultations = await _service.GetByMedecinAsync(request.IdMedecin, cancellationToken);
            return consultations.Select(c => new ConsultationPatientDto
            {
                Id = c.Id,
                IdPatient = c.IdPatient,
                IdMedecin = c.IdMedecin,
                NomPatient = c.NomPatient,
                NomMedecin = c.NomMedecin,
                DateConsultation = c.DateConsultation,
                Motif = c.Motif,
                Conclusion = c.Conclusion
            }).ToList();
        }
    }
}
