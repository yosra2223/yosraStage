using System;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Exceptions
{
    public class ReferralException : Exception
    {
        public ReferralErrorCode ErrorCode { get; }

        public ReferralException(ReferralErrorCode code, string message)
            : base(message)
        {
            ErrorCode = code;
        }

        public ReferralException(ReferralErrorCode code, string message, Exception inner)
            : base(message, inner)
        {
            ErrorCode = code;
        }
    }

}
