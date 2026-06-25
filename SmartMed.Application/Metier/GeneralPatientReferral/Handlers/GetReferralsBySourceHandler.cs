using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class GetReferralsBySourceHandler
        : IRequestHandler<GetReferralsBySourceQuery, IEnumerable<ReferralDto>>
    {
        private readonly IReferralService _service;

        public GetReferralsBySourceHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ReferralDto>> Handle(
            GetReferralsBySourceQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetBySourceAsync(request.IdMedecinSource);
        }
    }
}
