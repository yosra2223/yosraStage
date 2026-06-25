using MediatR;
using SmartMedIA.Application.Metier.Chat.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Commands
{
    public record SendMessageCommand(SendMessageDto Dto) : IRequest<long>;
}
