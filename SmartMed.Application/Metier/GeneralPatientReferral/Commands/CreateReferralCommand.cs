using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Commands
{
    public class CreateReferralCommand : IRequest<int>
    {
        public ReferralDto Referral { get; set; }
    }
}
 