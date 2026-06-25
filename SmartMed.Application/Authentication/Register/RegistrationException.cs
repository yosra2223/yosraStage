using System;
using System.Runtime.Serialization;

namespace SmartMed.Application.Authentication.Register
{
    [Serializable]
    public class RegistrationException : Exception
    {
        public int? ErrorCode { get; }
        public string? message { get; }
        public RegistrationException(string message, int? errorCode = null)
            : base(message)
        {
            ErrorCode = errorCode;
        }

        protected RegistrationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            ErrorCode = (int?)info.GetValue(nameof(ErrorCode), typeof(int?));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null) throw new ArgumentNullException(nameof(info));
            base.GetObjectData(info, context);
            info.AddValue(nameof(ErrorCode), ErrorCode, typeof(int?));
        }
    }
}
