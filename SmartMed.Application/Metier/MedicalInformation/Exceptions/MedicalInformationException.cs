using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Exceptions
{
 
        /// <summary>
        /// Exception spécifique aux informations médicales.
        /// </summary>
        public class MedicalInformationException : Exception
        {
            public MedicalInformationErrorCode ErrorCode { get; }

            public MedicalInformationException(MedicalInformationErrorCode errorCode, string message)
                : base(message)
            {
                ErrorCode = errorCode;
            }
        }
    

}
