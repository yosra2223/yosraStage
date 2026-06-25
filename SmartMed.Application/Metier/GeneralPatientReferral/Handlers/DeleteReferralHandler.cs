using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.Commands;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class DeleteReferralHandler
        : IRequestHandler<DeleteReferralCommand>
    {
        private readonly IReferralService _service;

        public DeleteReferralHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task Handle(
            DeleteReferralCommand request,
            CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
        }
    }
}
