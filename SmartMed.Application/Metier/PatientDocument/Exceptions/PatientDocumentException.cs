using System;

namespace SmartMed.Application.Metier.PatientDocument.Exceptions
{
    public abstract class PatientDocumentException : Exception
    {
        protected PatientDocumentException(string message)
            : base(message)
        {
        }
    }
}
