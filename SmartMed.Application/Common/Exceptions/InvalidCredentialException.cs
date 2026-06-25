using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Common.Exceptions
{
    public class InvalidCredentialException : Exception
    {
        public InvalidCredentialException(string message) : base(message) { }
    }
}

