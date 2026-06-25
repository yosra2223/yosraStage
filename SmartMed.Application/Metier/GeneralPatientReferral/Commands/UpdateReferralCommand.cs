using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Commands
{
    public record UpdateReferralCommand(int Id, ReferralDto ReferralDto) : IRequest;


}
