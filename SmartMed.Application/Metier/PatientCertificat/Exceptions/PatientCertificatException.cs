
namespace SmartMed.Application.Metier.PatientCertificat.Exceptions
{
    public class PatientCertificatException : Exception
    {
        public PatientCertificatErrorCode ErrorCode { get; }
        public PatientCertificatException(PatientCertificatErrorCode code, string message) : base(message)
        { ErrorCode = code; }
    }
}