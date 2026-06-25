using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class GetHistoriqueByIdHandler : IRequestHandler<GetHistoriqueByIdQuery, HistoriqueDto>
    {
        private readonly IHistoriqueService _service;

        public GetHistoriqueByIdHandler(IHistoriqueService service) => _service = service;

        public async Task<HistoriqueDto> Handle(GetHistoriqueByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetHistoriqueByIdAsync(request.Id);
        }
    }
}
