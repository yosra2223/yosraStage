using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.Patients.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, GeneralPatientDto>
    {
        private readonly IGeneralPatientService _service;

        public GetPatientByIdQueryHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<GeneralPatientDto> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
        {
            if (request == null || request.Id <= 0)
                throw new ArgumentException("Requête invalide : identifiant manquant ou incorrect.", nameof(request));

            var patient = await _service.GetByIdAsync(request.Id);
            if (patient == null)
                throw new PatientNotFoundException(request.Id);

            return patient;
        }
    }
}
