using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.Patients.Queries;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class SearchPatientsByIdentifiersQueryHandler
        : IRequestHandler<SearchPatientsByIdentifiersQuery, List<GeneralPatientDto>>
    {
        private readonly IGeneralPatientService _service;

        public SearchPatientsByIdentifiersQueryHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<List<GeneralPatientDto>> Handle(SearchPatientsByIdentifiersQuery request, CancellationToken cancellationToken)
        {
            var patients = await _service.SearchByIdentifiersAsync(request.Value);
            if (patients == null || !patients.Any())
                throw new PatientNotFoundException(-1, $"Aucun patient trouvé pour la valeur '{request.Value}'.");

            return patients;
        }
    }
}
