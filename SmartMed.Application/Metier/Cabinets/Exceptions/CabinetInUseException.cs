using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Exceptions
{
    public class CabinetInUseException : Exception
    {
        public CabinetInUseException(int id, string message)
            : base($"Cabinet {id} : {message}") { }
    }

}
