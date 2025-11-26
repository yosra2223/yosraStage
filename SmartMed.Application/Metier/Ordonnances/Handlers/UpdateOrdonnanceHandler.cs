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
    public class UpdateOrdonnanceHandler : IRequestHandler<UpdateOrdonnanceCommand>
    {
        private readonly IOrdonnanceService _service;
        public UpdateOrdonnanceHandler(IOrdonnanceService service) => _service = service;

        public async Task Handle(UpdateOrdonnanceCommand request, CancellationToken ct)
            => await _service.UpdateOrdonnanceAsync(request.Id, request.Ordonnance, ct);
    }
}
