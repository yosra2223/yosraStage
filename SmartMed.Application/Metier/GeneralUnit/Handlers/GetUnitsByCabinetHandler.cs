using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Application.Metier.GeneralUnit.Queries;

public class GetUnitsByCabinetHandler
    : IRequestHandler<GetUnitsByCabinetQuery, IEnumerable<UnitDto>>
{
    private readonly IUnitService _service;

    public GetUnitsByCabinetHandler(IUnitService service) => _service = service;

    public async Task<IEnumerable<UnitDto>> Handle(GetUnitsByCabinetQuery request, CancellationToken cancellationToken)
        => await _service.GetByCabinetAsync(request.IdCabinet);
}
