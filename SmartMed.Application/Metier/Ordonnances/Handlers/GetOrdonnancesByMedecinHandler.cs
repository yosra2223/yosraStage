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
    public class GetOrdonnancesByMedecinHandler : IRequestHandler<GetOrdonnancesByMedecinQuery, List<OrdonnanceDto>>
    {
        private readonly IOrdonnanceService _service;
        public GetOrdonnancesByMedecinHandler(IOrdonnanceService service) => _service = service;

        public async Task<List<OrdonnanceDto>> Handle(GetOrdonnancesByMedecinQuery request, CancellationToken ct)
            => await _service.GetOrdonnancesByMedecinAsync(request.IdMedecin, ct);
    }
}
