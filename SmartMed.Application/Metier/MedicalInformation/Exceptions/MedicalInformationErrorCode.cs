using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Exceptions
{
 
        /// <summary>
        /// Codes d’erreurs pour la gestion des informations médicales.
        /// </summary>
        public enum MedicalInformationErrorCode
        {
            InformationNotFound = 1,
            CabinetNotFound = 2,
            InvalidLabel = 3,
            AlreadyArchived = 4
        }
    

}
