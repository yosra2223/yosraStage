using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.Commands;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Handlers
{
    public class CreateReferralCommandHandler
        : IRequestHandler<CreateReferralCommand, int>
    {
        private readonly IReferralService _service;

        public CreateReferralCommandHandler(IReferralService service)
        {
            _service = service;
        }

        public async Task<int> Handle(
            CreateReferralCommand request,
            CancellationToken cancellationToken)
        {
            // Appel du service métier
            return await _service.CreateAsync(request.Referral);
        }
    }
}
