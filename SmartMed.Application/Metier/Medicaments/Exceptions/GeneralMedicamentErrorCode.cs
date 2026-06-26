using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Exceptions
{
  
        public enum GeneralMedicamentErrorCode
        {
            MedicamentNotFound = 1,
            MedicamentArchived = 2,
            InvalidQuantity = 3,
            CabinetNotLinked = 4,
            DuplicateName = 5
        }
    

}
