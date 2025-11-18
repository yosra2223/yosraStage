using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.Patients.Queries;

namespace SmartMed.Application.Metier.Patients.Handlers
{
    public class GetAllPatientsByCabinetIdQueryHandler : IRequestHandler<GetAllPatientsByCabinetIdQuery, List<GeneralPatientDto>>
    {
        private readonly IGeneralPatientService _service;

        public GetAllPatientsByCabinetIdQueryHandler(IGeneralPatientService service)
        {
            _service = service;
        }

        public async Task<List<GeneralPatientDto>> Handle(GetAllPatientsByCabinetIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAllByCabinetIdAsync(request.CabinetId);
        }
    }
}
