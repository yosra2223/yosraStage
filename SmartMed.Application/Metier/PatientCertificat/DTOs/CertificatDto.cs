using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientCertificat.DTOs
{
    public record CertificatDto(int Id, int IdPatient, int IdMedecin, string NomPatient, string NomMedecin, DateTime DateCertificat, string TypeCertificat, string DocumentPath);
}
