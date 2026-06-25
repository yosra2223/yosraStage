using System;

namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public class ChatException : Exception
    {
        public ChatErrorCode ErrorCode { get; }

        public ChatException(ChatErrorCode errorCode, string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
