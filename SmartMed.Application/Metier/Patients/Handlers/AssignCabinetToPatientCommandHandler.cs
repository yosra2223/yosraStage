using MediatR;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class AssignCabinetToPatientCommandHandler : IRequestHandler<AssignCabinetToPatientCommand, bool>
    {
        private readonly IGeneralPatientService _service;

        public AssignCabinetToPatientCommandHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(AssignCabinetToPatientCommand request, CancellationToken cancellationToken)
        {
            var success = await _service.AssignCabinetAsync(request.PatientId, request.CabinetId);
            if (!success)
                throw new PatientNotFoundException(request.PatientId);

            return true;
        }

    }
}
