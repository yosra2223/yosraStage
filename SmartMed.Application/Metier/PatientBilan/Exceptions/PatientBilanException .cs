using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Exceptions
{
    public class PatientBilanException : Exception
    {
        public PatientBilanErrorCode ErrorCode { get; }

        public PatientBilanException(PatientBilanErrorCode code, string message)
            : base(message)
        {
            ErrorCode = code;
        }
    }
}
