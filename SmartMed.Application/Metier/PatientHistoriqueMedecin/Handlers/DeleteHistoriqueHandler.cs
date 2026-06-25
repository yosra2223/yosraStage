using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Handlers
{
    public class DeleteHistoriqueHandler : IRequestHandler<DeleteHistoriqueCommand, Unit>
    {
        private readonly IHistoriqueService _service;

        public DeleteHistoriqueHandler(IHistoriqueService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(
            DeleteHistoriqueCommand request,
            CancellationToken cancellationToken)
        {
            await _service.DeleteHistoriqueAsync(request.Id);
            return Unit.Value;
        }
    }
}
