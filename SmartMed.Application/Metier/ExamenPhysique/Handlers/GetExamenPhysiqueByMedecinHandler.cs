using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Queries;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class GetExamenPhysiqueByMedecinHandler : IRequestHandler<GetExamenPhysiqueByMedecinQuery, IEnumerable<ExamenPhysiqueDto>>
    {
        private readonly IExamenPhysiqueService _service;

        public GetExamenPhysiqueByMedecinHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ExamenPhysiqueDto>> Handle(GetExamenPhysiqueByMedecinQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByMedecinAsync(request.IdMedecin);
        }
    }
}
