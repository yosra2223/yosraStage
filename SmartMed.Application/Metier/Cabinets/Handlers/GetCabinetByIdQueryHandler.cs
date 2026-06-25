using MediatR;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Cabinets.Queries;

namespace SmartMed.Application.Metier.Cabinets.Handlers
{
    public class GetCabinetByIdQueryHandler : IRequestHandler<GetCabinetByIdQuery, CabinetDto?>
    {
        private readonly ICabinetService _service;

        public GetCabinetByIdQueryHandler(ICabinetService service) => _service = service;

        public async Task<CabinetDto?> Handle(GetCabinetByIdQuery request, CancellationToken cancellationToken)
        {
            var cabinet = await _service.GetByIdAsync(request.Id);
            if (cabinet == null)
                throw new CabinetNotFoundException(request.Id);

            return cabinet;
        }
    }
}
