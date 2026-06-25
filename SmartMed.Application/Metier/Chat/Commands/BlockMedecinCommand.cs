using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Commands
{
    public record BlockMedecinCommand(int IdMedecinSource, int IdMedecinTarget, string Motif) : IRequest<Unit>;
}
