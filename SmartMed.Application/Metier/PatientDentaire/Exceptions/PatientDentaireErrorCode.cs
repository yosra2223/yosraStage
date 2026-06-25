using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Exceptions
{
    public enum PatientDentaireErrorCode 
    {
        NotFound = 404, 
        ValidationError = 400,
        DatabaseError = 500, 
        Unauthorized = 401, 
        Archived = 410 
    }
}
