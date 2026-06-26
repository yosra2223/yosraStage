using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Exceptions
{
    public class PatientAllergieException : Exception
    {
        public PatientAllergieErrorCode ErrorCode { get; }

        public PatientAllergieException(PatientAllergieErrorCode errorCode, string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
