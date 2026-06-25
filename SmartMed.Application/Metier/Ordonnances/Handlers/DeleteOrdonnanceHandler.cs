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
    public class DeleteOrdonnanceHandler : IRequestHandler<DeleteOrdonnanceCommand>
    {
        private readonly IOrdonnanceService _service;
        public DeleteOrdonnanceHandler(IOrdonnanceService service) => _service = service;

        public async Task Handle(DeleteOrdonnanceCommand request, CancellationToken ct)
            => await _service.DeleteOrdonnanceAsync(request.Id, ct);
    }
}
