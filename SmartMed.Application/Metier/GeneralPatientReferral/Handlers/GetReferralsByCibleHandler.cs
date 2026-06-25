using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class GetReferralsByCibleHandler
        : IRequestHandler<GetReferralsByCibleQuery, IEnumerable<ReferralDto>>
    {
        private readonly IReferralService _service;

        public GetReferralsByCibleHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ReferralDto>> Handle(
            GetReferralsByCibleQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByCibleAsync(request.IdMedecinCible);
        }
    }
}
