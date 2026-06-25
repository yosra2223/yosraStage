using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class UpdateHistoriqueHandler : IRequestHandler<UpdateHistoriqueCommand, Unit>
    {
        private readonly IHistoriqueService _service;

        public UpdateHistoriqueHandler(IHistoriqueService service) => _service = service;

        public async Task<Unit> Handle(UpdateHistoriqueCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateHistoriqueAsync(request);
            return Unit.Value; // ✅ retourne Unit pour respecter l’interface
        }
    }
}
