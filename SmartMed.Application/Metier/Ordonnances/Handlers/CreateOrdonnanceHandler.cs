using MediatR;
using SmartMed.Application.Metier.Ordonnances.Commands;
using SmartMed.Application.Metier.Ordonnances.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Handlers
{
    public class CreateOrdonnanceHandler : IRequestHandler<CreateOrdonnanceCommand, int>
    {
        private readonly IOrdonnanceService _service;
        public CreateOrdonnanceHandler(IOrdonnanceService service) => _service = service;

        public async Task<int> Handle(CreateOrdonnanceCommand request, CancellationToken ct)
            => await _service.CreateOrdonnanceAsync(request.Ordonnance, ct);
    }
}
