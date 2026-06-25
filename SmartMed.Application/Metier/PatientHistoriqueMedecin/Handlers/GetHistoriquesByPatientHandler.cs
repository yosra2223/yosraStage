using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class GetHistoriquesByPatientHandler : IRequestHandler<GetHistoriquesByPatientQuery, IEnumerable<HistoriqueDto>>
    {
        private readonly IHistoriqueService _service;

        public GetHistoriquesByPatientHandler(IHistoriqueService service) => _service = service;

        public async Task<IEnumerable<HistoriqueDto>> Handle(GetHistoriquesByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetHistoriquesByPatientAsync(request.IdPatient);
        }
    }
}
