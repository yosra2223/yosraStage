using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Commands;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class CreateExamenPhysiqueHandler : IRequestHandler<CreateExamenPhysiqueCommand, int>
    {
        private readonly IExamenPhysiqueService _service;

        public CreateExamenPhysiqueHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateExamenPhysiqueCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateExamenPhysiqueAsync(request);
        }
    }
}
