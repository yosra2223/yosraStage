using MediatR;
using SmartMed.Application.Metier.PatientDocument.Queries;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using System.Collections.Generic;
using SmartMed.Application.Metier.PatientDocument.Interfaces;

namespace SmartMed.Application.Metier.PatientDocument.Handlers
{
    public class GetPatientDocumentsByPatientHandler
        : IRequestHandler<GetPatientDocumentsByPatientQuery, List<PatientDocumentDto>>
    {
        private readonly IPatientDocument _service;

        public GetPatientDocumentsByPatientHandler(IPatientDocument service)
        {
            _service = service;
        }

        public async Task<List<PatientDocumentDto>> Handle(
            GetPatientDocumentsByPatientQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByPatientAsync(request.IdPatient);
        }
    }
}
