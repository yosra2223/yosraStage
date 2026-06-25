using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Application.Metier.GeneralUnit.Queries;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.GeneralUnit.Handlers
{
    public class GetAllUnitsHandler : IRequestHandler<GetAllUnitsQuery, IEnumerable<UnitDto>>
    {
        private readonly IUnitService _service;

        public GetAllUnitsHandler(IUnitService service) => _service = service;

        public async Task<IEnumerable<UnitDto>> Handle(GetAllUnitsQuery request, CancellationToken cancellationToken)
            => await _service.GetAllAsync();
    }
}
