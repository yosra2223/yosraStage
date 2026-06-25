using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Queries;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class GetExamenPhysiqueByPatientHandler : IRequestHandler<GetExamenPhysiqueByPatientQuery, IEnumerable<ExamenPhysiqueDto>>
    {
        private readonly IExamenPhysiqueService _service;

        public GetExamenPhysiqueByPatientHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ExamenPhysiqueDto>> Handle(GetExamenPhysiqueByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByPatientAsync(request.IdPatient);
        }
    }
}
