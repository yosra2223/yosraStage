using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Commands
{
    public record DeleteMessageCommand(int MessageId) : IRequest<bool>;

}
