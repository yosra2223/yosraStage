using MediatR;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Application.Metier.GeneralUnit.Queries;

namespace SmartMed.Application.Metier.GeneralUnit.Handlers
{
    public class GetUnitByIdHandler : IRequestHandler<GetUnitByIdQuery, UnitDto?>
    {
        private readonly IUnitService _service;

        public GetUnitByIdHandler(IUnitService service)
            => _service = service;

        public async Task<UnitDto?> Handle(GetUnitByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
