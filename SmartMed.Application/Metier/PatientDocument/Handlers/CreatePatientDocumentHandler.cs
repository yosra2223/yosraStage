using MediatR;
using SmartMed.Application.Metier.PatientDocument.Commands;
using SmartMed.Application.Metier.PatientDocument.Interfaces;

namespace SmartMed.Application.Metier.PatientDocument.Handlers
{
    public class CreatePatientDocumentHandler
        : IRequestHandler<CreatePatientDocumentCommand, int>
    {
        private readonly IPatientDocument _service;

        public CreatePatientDocumentHandler(IPatientDocument service)
        {
            _service = service;
        }

        public async Task<int> Handle(
            CreatePatientDocumentCommand request,
            CancellationToken cancellationToken)
        {
            return await _service.CreateAsync(request.Dto);
        }
    }
}
