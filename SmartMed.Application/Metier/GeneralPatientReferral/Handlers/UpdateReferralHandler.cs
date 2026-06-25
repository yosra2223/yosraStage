using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.Commands;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class UpdateReferralHandler
        : IRequestHandler<UpdateReferralCommand>
    {
        private readonly IReferralService _service;

        public UpdateReferralHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task Handle(
            UpdateReferralCommand request,
            CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.ReferralDto);
        }
    }
}
