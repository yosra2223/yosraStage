using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Exceptions
{

        public class GeneralMedicamentException : Exception
        {
            public GeneralMedicamentErrorCode ErrorCode { get; }

            public GeneralMedicamentException(GeneralMedicamentErrorCode errorCode, string message)
                : base(message)
            {
                ErrorCode = errorCode;
            }
        }
    

}
