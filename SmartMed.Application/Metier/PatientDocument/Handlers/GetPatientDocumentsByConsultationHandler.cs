using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Application.Metier.PatientDocument.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDocument.Handlers
{
    public class GetPatientDocumentsByConsultationHandler
        : IRequestHandler<GetPatientDocumentsByConsultationQuery, List<PatientDocumentDto>>
    {
        private readonly IPatientDocument _service;

        public GetPatientDocumentsByConsultationHandler(IPatientDocument service)
        {
            _service = service;
        }

        public async Task<List<PatientDocumentDto>> Handle(
            GetPatientDocumentsByConsultationQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByConsultationAsync(request.IdConsultation);
        }
    }
}
