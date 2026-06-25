using MediatR;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using SmartMed.Application.Metier.Ordonnances.Interfaces;
using SmartMed.Application.Metier.Ordonnances.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Handlers
{
    public class GetOrdonnanceByIdHandler : IRequestHandler<GetOrdonnanceByIdQuery, OrdonnanceDto>
    {
        private readonly IOrdonnanceService _service;
        public GetOrdonnanceByIdHandler(IOrdonnanceService service) => _service = service;

        public async Task<OrdonnanceDto> Handle(GetOrdonnanceByIdQuery request, CancellationToken ct)
            => await _service.GetOrdonnanceByIdAsync(request.Id, ct);
    }
}
