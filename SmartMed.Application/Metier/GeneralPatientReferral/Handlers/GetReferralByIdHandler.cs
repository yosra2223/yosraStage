using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class GetReferralByIdHandler
        : IRequestHandler<GetReferralByIdQuery, ReferralDto>
    {
        private readonly IReferralService _service;

        public GetReferralByIdHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task<ReferralDto> Handle(
            GetReferralByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
