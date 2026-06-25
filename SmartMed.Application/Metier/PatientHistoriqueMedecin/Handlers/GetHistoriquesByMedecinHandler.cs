using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class GetHistoriquesByMedecinHandler : IRequestHandler<GetHistoriquesByMedecinQuery, IEnumerable<HistoriqueDto>>
    {
        private readonly IHistoriqueService _service;

        public GetHistoriquesByMedecinHandler(IHistoriqueService service) => _service = service;

        public async Task<IEnumerable<HistoriqueDto>> Handle(GetHistoriquesByMedecinQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetHistoriquesByMedecinAsync(request.IdMedecin);
        }
    }
}
