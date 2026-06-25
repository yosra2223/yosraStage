using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Queries;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class GetExamenPhysiqueByConsultationHandler : IRequestHandler<GetExamenPhysiqueByConsultationQuery, IEnumerable<ExamenPhysiqueDto>>
    {
        private readonly IExamenPhysiqueService _service;

        public GetExamenPhysiqueByConsultationHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ExamenPhysiqueDto>> Handle(GetExamenPhysiqueByConsultationQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByConsultationAsync(request.IdConsultation);
        }
    }
}
