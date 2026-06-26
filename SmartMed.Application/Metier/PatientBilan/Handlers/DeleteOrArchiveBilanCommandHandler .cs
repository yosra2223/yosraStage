using MediatR;
using SmartMed.Application.Metier.PatientBilan.Commands;
using SmartMed.Application.Metier.PatientBilan.Interfaces;

namespace SmartMed.Application.Metier.PatientBilan.Handlers
{
    public class DeleteOrArchiveBilanCommandHandler : IRequestHandler<DeleteOrArchiveBilanCommand, bool>
    {
        private readonly IPatientBilanService _service;

        public DeleteOrArchiveBilanCommandHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteOrArchiveBilanCommand request, CancellationToken ct)
        {
            // Vérifier si le bilan existe
            var bilan = await _service.GetByIdAsync(request.Id, ct);
            if (bilan == null)
                return false;

            // Supprimer ou archiver
            bool archive = request.Mode == DeleteMode.Archive;
            await _service.DeleteOrArchiveAsync(request.Id, archive, request.User, ct);

            return true;
        }
    }
}
