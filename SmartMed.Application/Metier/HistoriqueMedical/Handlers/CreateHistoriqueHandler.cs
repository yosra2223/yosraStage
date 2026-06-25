using MediatR;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;

public class CreateHistoriqueHandler : IRequestHandler<CreateHistoriqueCommand, int>
{
    private readonly IHistoriqueMedicalService _service;

    public CreateHistoriqueHandler(IHistoriqueMedicalService service)
    {
        _service = service;
    }

    public async Task<int> Handle(CreateHistoriqueCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CreateAsync(request);
        }
        catch (ConsultationConflictException ex)
        {
            throw;
        }
        catch (ConsultationNotFoundException ex)
        {
            throw;
        }
    }
}