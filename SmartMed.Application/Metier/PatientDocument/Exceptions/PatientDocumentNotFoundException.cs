using System;

namespace SmartMed.Application.Metier.PatientDocument.Exceptions
{
    public class PatientDocumentNotFoundException : PatientDocumentException
    {
        public PatientDocumentNotFoundException(string message)
            : base(message)
        {
        }
    }
}
