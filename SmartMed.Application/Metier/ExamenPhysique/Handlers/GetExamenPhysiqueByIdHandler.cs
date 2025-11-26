using MediatR;
using SmartMed.Application.Metier.ExamenPhysique.Queries;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;

namespace SmartMed.Application.Metier.ExamenPhysique.Handlers
{
    public class GetExamenPhysiqueByIdHandler : IRequestHandler<GetExamenPhysiqueByIdQuery, ExamenPhysiqueDto>
    {
        private readonly IExamenPhysiqueService _service;

        public GetExamenPhysiqueByIdHandler(IExamenPhysiqueService service)
        {
            _service = service;
        }

        public async Task<ExamenPhysiqueDto> Handle(GetExamenPhysiqueByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
