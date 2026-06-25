using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;

public class UpdateHistoriqueHandler
    : IRequestHandler<UpdateHistoriqueCommand, int>
{
    private readonly IHistoriqueMedicalService _service;

    public UpdateHistoriqueHandler(IHistoriqueMedicalService service)
    {
        _service = service;
    }

    public async Task<int> Handle(
        UpdateHistoriqueCommand request,
        CancellationToken cancellationToken)
    {
        return await _service.UpdateAsync(request);
    }
}
