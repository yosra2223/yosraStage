using MediatR;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class DisablePatientCommandHandler : IRequestHandler<DisablePatientCommand, bool>
    {
        private readonly IGeneralPatientService _service;

        public DisablePatientCommandHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DisablePatientCommand request, CancellationToken cancellationToken)
        {
            //var patient = await _service.GetByIdAsync(request.PatientId);
            //if (patient == null)
            //    throw new PatientNotFoundException(request.PatientId, $"Impossible de désactiver : patient {request.PatientId} introuvable.");

            //patient.Enabled = false;
            return await _service.DisableAsync(request.PatientId);
        }
    }
}
