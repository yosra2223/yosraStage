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
    public class GetConsultationByIdHandler : IRequestHandler<GetConsultationByIdQuery, ConsultationPatientDto>
    {
        private readonly IPatientConsultationService _service;

        public GetConsultationByIdHandler(IPatientConsultationService service)
        {
            _service = service;
        }

        public async Task<ConsultationPatientDto> Handle(GetConsultationByIdQuery request, CancellationToken cancellationToken)
        {
            var consult = await _service.GetByIdAsync(request.Id, cancellationToken);
            return new ConsultationPatientDto
            {
                Id = consult.Id,
                IdPatient = consult.IdPatient,
                IdMedecin = consult.IdMedecin,
                NomPatient = consult.NomPatient,
                NomMedecin = consult.NomMedecin,
                DateConsultation = consult.DateConsultation,
                Motif = consult.Motif,
                Conclusion = consult.Conclusion
            };
        }
    }
}
