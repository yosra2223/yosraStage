using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Exceptions
{
    public class PatientDentaireException : Exception 
    {
        public PatientDentaireErrorCode ErrorCode { get; } 
        public PatientDentaireException(PatientDentaireErrorCode code, string message) 
            : base(message)
        {
            ErrorCode = code; 
        } 
    }
}
