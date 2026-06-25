using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Exceptions
{
    public enum MessageErrorCode
    {
        None = 0,

        // Message
        MessageNotFound = 1,
        MessageAlreadyRead = 2,
        UnauthorizedAccess = 3,

        // Attachments
        AttachmentNotFound = 10,
        AttachmentInvalidType = 11,
        AttachmentTooLarge = 12,

        // Général
        DatabaseError = 20,
        ValidationError = 21
    }

}
