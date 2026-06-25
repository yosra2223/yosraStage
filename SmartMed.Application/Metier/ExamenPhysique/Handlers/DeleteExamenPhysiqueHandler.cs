using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Commands;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class DeleteExamenPhysiqueHandler : IRequestHandler<DeleteExamenPhysiqueCommand, Unit>
    {
        private readonly IExamenPhysiqueService _service;

        public DeleteExamenPhysiqueHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(DeleteExamenPhysiqueCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteExamenPhysiqueAsync(request.Id);
            return Unit.Value;
        }
    }
}
