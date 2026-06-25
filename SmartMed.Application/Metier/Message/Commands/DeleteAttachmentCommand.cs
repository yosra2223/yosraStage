using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Commands
{
    public record DeleteAttachmentCommand(int MessageId, int AttachmentId) : IRequest<bool>;

}
