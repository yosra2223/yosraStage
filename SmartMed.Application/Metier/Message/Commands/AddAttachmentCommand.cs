using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Commands
{
    public record AddAttachmentCommand(int MessageId, GeneralMessageAttachment Attachment)
      : IRequest<GeneralMessageAttachment>;

}
