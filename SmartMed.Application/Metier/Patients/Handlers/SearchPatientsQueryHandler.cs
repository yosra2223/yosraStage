using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.Patients.Queries;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class SearchPatientsQueryHandler
        : IRequestHandler<SearchPatientsQuery, List<GeneralPatientDto>>
    {
        private readonly IGeneralPatientService _service;

        public SearchPatientsQueryHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<List<GeneralPatientDto>> Handle(SearchPatientsQuery request, CancellationToken cancellationToken)
        {
            var patients = await _service.SearchAsync(request.Nom);
            if (patients == null || !patients.Any())
                throw new PatientNotFoundException(-1, $"Aucun patient trouvé pour le critère '{request.Nom}'.");

            return patients;
        }
    }
}
