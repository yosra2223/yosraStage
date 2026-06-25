using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;

public class UpdateTypeMedicamentHandler
    : IRequestHandler<UpdateTypeMedicamentCommand, bool>
{
    private readonly ITypeMedicamentService _service;

    public UpdateTypeMedicamentHandler(ITypeMedicamentService service)
        => _service = service;

    public async Task<bool> Handle(UpdateTypeMedicamentCommand request, CancellationToken cancellationToken)
    {
        var success = await _service.UpdateAsync(request);

        if (!success)
            throw new Exception($"Type Médicament {request.Id} introuvable.");

        return true;
    }
}
