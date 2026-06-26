using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Exceptions
{
    public enum PatientBilanErrorCode
    {
        ValidationError = 1,
       // PatientNotFound = 2,
        MedecinNotFound = 3,
        ConsultationNotFound = 4,
        BilanNotFound = 5,
        PatientHasNoBilans = 6,
        BilanAlreadyExists = 7,
        ArchiveError = 8
    }
}
