using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Exceptions
{
    public enum MedicamentErrorCode
    {
        NotFound = 404,
        InvalidData = 400,
        Conflict = 409,
        Unauthorized = 401
    }
}
