using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientCertificat.DTOs
{
    public record UpdateCertificatDto(string TypeCertificat, string DocumentPath);
}
