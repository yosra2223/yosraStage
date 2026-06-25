using MediatR;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, bool>
    {
        private readonly IGeneralPatientService _service;

        public DeletePatientCommandHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            var success = await _service.DeleteAsync(request.Id);
            if (!success)
                throw new PatientNotFoundException(request.Id, $"Impossible de supprimer : patient {request.Id} introuvable.");

            return true;
        }
    }
}
