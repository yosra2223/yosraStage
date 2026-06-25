using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class GetReferralsByPatientHandler
        : IRequestHandler<GetReferralsByPatientQuery, IEnumerable<ReferralDto>>
    {
        private readonly IReferralService _service;

        public GetReferralsByPatientHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<ReferralDto>> Handle(
            GetReferralsByPatientQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByPatientAsync(request.IdPatient);
        }
    }
}
