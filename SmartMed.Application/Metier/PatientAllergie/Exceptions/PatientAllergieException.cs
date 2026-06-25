using System;
namespace SmartMed.Application.Metier.PatientAllergie.Exceptions
{
    public class PatientAllergieException : Exception
    {
        public int ErrorCode { get; }
        public PatientAllergieException(int errorCode, string message) : base(message) { ErrorCode = errorCode; }
    }
}
