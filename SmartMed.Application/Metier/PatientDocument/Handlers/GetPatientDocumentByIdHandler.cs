using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Application.Metier.PatientDocument.Queries;

namespace SmartMed.Application.Metier.PatientDocument.Handlers
{
    public class GetPatientDocumentByIdHandler
        : IRequestHandler<GetPatientDocumentByIdQuery, PatientDocumentDto>
    {
        private readonly IPatientDocument _service;

        public GetPatientDocumentByIdHandler(IPatientDocument service)
        {
            _service = service;
        }

        public async Task<PatientDocumentDto> Handle(
            GetPatientDocumentByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
