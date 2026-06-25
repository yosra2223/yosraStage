using MediatR;
using SmartMed.Application.Metier.PatientCertificat.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientCertificat.Queries
{
    public record GetCertificatsByPatientQuery(int IdPatient) : IRequest<IEnumerable<CertificatDto>>;
}
