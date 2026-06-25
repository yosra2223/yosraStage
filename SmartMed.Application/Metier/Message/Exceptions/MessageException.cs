using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Exceptions
{
    public class MessageException : Exception
    {
        public MessageErrorCode ErrorCode { get; }

        public MessageException(MessageErrorCode errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }
    }

}
