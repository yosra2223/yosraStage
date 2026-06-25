using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Exceptions
{
    public class MedicamentException : Exception
    {
        public MedicamentErrorCode ErrorCode { get; }

        public MedicamentException(MedicamentErrorCode code, string message) : base(message)
        {
            ErrorCode = code;
        }
    }
}
