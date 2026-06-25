using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Commands
{
    public record MarkMessageReadCommand(long IdMessage, int IdMedecinReader) : IRequest<Unit>;
}
