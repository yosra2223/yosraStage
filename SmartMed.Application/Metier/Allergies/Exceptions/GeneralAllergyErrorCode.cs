using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Exceptions
{
  
        public enum GeneralAllergyErrorCode
        {
            ValidationError = 1,
            AllergyNotFound = 2,
            AllergyAlreadyExists = 3,
            AllergyArchived = 4,
            ArchiveError = 5,
            DeleteError = 6
        }
    

}
