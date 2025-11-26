using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Exceptions
{
    /// <summary>
    /// Exception métier générique avec code et contexte.
    /// </summary>
    public abstract class BusinessException : Exception
    {
        public ErrorCode Code { get; }
        public object? Context { get; }

        protected BusinessException(string message, ErrorCode code, object? context = null)
            : base(message)
        {
            Code = code;
            Context = context;
        }
    }
}
