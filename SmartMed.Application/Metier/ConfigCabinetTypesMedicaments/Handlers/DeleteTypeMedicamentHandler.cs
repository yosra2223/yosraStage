using MediatR;

using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Handlers
{
    public class DeleteTypeMedicamentHandler
        : IRequestHandler<DeleteTypeMedicamentCommand, bool>
    {
        private readonly ITypeMedicamentService _service;

        public DeleteTypeMedicamentHandler(ITypeMedicamentService service)
            => _service = service;

        public async Task<bool> Handle(DeleteTypeMedicamentCommand request, CancellationToken cancellationToken)
        {
            var success = await _service.DeleteAsync(request.Id);

            // Si la suppression échoue, on lance une exception CabinetNotFoundException
            if (!success)
                throw new Exception(
                  
                    $"Impossible de supprimer : cabinet {request.Id} introuvable."
                );

            return true;
        }
    }            

}
