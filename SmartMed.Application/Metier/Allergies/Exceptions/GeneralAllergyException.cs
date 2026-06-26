using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Exceptions
{
  
        public class GeneralAllergyException : Exception
        {
            public GeneralAllergyErrorCode ErrorCode { get; }

            public GeneralAllergyException(GeneralAllergyErrorCode code, string message)
                : base(message)
            {
                ErrorCode = code;
            }
        }
    

}
