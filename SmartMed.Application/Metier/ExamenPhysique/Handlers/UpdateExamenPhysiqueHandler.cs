using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Commands;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class UpdateExamenPhysiqueHandler : IRequestHandler<UpdateExamenPhysiqueCommand, Unit>
    {
        private readonly IExamenPhysiqueService _service;

        public UpdateExamenPhysiqueHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(UpdateExamenPhysiqueCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateExamenPhysiqueAsync(request);
            return Unit.Value;
        }
    }
}
