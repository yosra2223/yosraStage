using MediatR;
using SmartMed.Application.Metier.PatientDocument.Commands;
using SmartMed.Application.Metier.PatientDocument.Interfaces;

public class UpdatePatientDocumentHandler
    : IRequestHandler<UpdatePatientDocumentCommand, Unit>
{
    private readonly IPatientDocument _service;

    public UpdatePatientDocumentHandler(IPatientDocument service)
    {
        _service = service;
    }

    public async Task<Unit> Handle(
        UpdatePatientDocumentCommand request,
        CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(request.Id, request.Dto);
        return Unit.Value;
    }
}
