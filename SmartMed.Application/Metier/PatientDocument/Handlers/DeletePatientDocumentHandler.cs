using MediatR;
using SmartMed.Application.Metier.PatientDocument.Commands;
using SmartMed.Application.Metier.PatientDocument.Interfaces;

public class DeletePatientDocumentHandler
    : IRequestHandler<DeletePatientDocumentCommand, Unit>
{
    private readonly IPatientDocument _service;

    public DeletePatientDocumentHandler(IPatientDocument service)
    {
        _service = service;
    }

    public async Task<Unit> Handle(
        DeletePatientDocumentCommand request,
        CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(request.Id);
        return Unit.Value;
    }
}
