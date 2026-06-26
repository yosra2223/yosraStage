using MediatR;
using SmartMed.Application.Metier.PatientBilan.Commands;
using SmartMed.Application.Metier.PatientBilan.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Handlers
{
    public class DeletePatientBilanHandler : IRequestHandler<DeleteOrArchiveBilanCommand, bool>
    {
        private readonly IPatientBilanService _service;

        public DeletePatientBilanHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteOrArchiveBilanCommand request, CancellationToken cancellationToken)
        {
            // Récupérer le bilan par ID
            var bilan = await _service.GetByIdAsync(request.Id, cancellationToken);
            if (bilan == null)
                return false;

            // Supprimer ou archiver le bilan
            bool archive = request.Mode == DeleteMode.Archive;
            await _service.DeleteOrArchiveAsync(request.Id, archive, request.User, cancellationToken);

            return true;
        }
    }
}
