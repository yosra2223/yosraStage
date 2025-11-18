using MediatR;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Cabinets.Interfaces;

namespace SmartMed.Application.Metier.Cabinets.Handlers
{
    public class DeleteCabinetCommandHandler : IRequestHandler<DeleteCabinetCommand, bool>
    {
        private readonly ICabinetService _service;

        public DeleteCabinetCommandHandler(ICabinetService service) => _service = service;

        public async Task<bool> Handle(DeleteCabinetCommand request, CancellationToken cancellationToken)
        {
            var hasPatients = await _service.HasLinkedPatientsAsync(request.Id);
            if (hasPatients)
                throw new CabinetInUseException(request.Id, "Ce cabinet est encore associé à des patients.");

            var success = await _service.DeleteAsync(request.Id);
            if (!success)
                throw new CabinetNotFoundException(request.Id, $"Impossible de supprimer : cabinet {request.Id} introuvable.");

            return true;
        }

    }
}
