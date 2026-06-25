using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.Patients.Queries;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class GetPatientDossierQueryHandler : IRequestHandler<GetPatientDossierQuery, PatientDossierDto>
    {
        private readonly IGeneralPatientService _service;

        public GetPatientDossierQueryHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<PatientDossierDto> Handle(GetPatientDossierQuery request, CancellationToken cancellationToken)
        {
            var patient = await _service.GetByIdAsync(request.PatientId);
            if (patient == null)
                throw new PatientNotFoundException(request.PatientId);

            // Tu peux enrichir ici avec diagnostics, rendez-vous, etc.
            return new PatientDossierDto
            {
                Patient = patient,
               
            };
        }
    }
}
