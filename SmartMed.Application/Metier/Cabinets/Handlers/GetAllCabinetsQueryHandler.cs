using MediatR;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Cabinets.Queries;

namespace SmartMed.Application.Metier.Cabinets.Handlers
{
    public class GetAllCabinetsQueryHandler : IRequestHandler<GetAllCabinetsQuery, List<CabinetDto>>
    {
        private readonly ICabinetService _service;

        public GetAllCabinetsQueryHandler(ICabinetService service)
        {
            _service = service;
        }

        public async Task<List<CabinetDto>> Handle(GetAllCabinetsQuery request, CancellationToken cancellationToken)
        {
            var cabinets = await _service.GetAllAsync();
            return cabinets;
        }
    }
}
