using MediatR;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Queries
{
    public record GetReferralsByPatientQuery(int IdPatient)
       : IRequest<IEnumerable<ReferralDto>>;
}
