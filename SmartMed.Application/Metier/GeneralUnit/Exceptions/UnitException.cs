using System;

namespace SmartMed.Application.Metier.GeneralUnit.Exceptions
{
    public class UnitException : Exception
    {
        public UnitErrorCode ErrorCode { get; }

        public UnitException(UnitErrorCode code, string message) : base(message)
        {
            ErrorCode = code;
        }
    }
}
