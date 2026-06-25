using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Application.Metier.PatientDocument.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDocument.Handlers
{
    public class GetPatientDocumentsByMedecinHandler
        : IRequestHandler<GetPatientDocumentsByMedecinQuery, List<PatientDocumentDto>>
    {
        private readonly IPatientDocument _service;

        public GetPatientDocumentsByMedecinHandler(IPatientDocument service)
        {
            _service = service;
        }

        public async Task<List<PatientDocumentDto>> Handle(
            GetPatientDocumentsByMedecinQuery request,
            CancellationToken cancellationToken)
        {
            // Calls the service method to get all documents for the doctor
            return await _service.GetByMedecinAsync(request.IdMedecin);
        }
    }
}
