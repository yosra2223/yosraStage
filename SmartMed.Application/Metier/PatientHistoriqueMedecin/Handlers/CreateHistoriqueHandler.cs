using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class CreateHistoriqueHandler : IRequestHandler<CreateHistoriqueCommand, int>
    {
        private readonly IHistoriqueService _service;

        public CreateHistoriqueHandler(IHistoriqueService service) => _service = service;

        public async Task<int> Handle(CreateHistoriqueCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateHistoriqueAsync(request);
        }
    }
}
