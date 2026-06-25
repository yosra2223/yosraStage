using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Common.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(int id, string message)
            : base($"L’utilisateur avec l’Id {id} est introuvable.") { }
    }
}
