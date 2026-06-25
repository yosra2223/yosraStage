using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Exceptions
{
    public class TypeMedicamentException : Exception
    {
        public TypeMedicamentErrorCode ErrorCode { get; }

        public TypeMedicamentException(TypeMedicamentErrorCode errorCode, string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
