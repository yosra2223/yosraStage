using MediatR;
using SmartMed.Application.Metier.Message.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.Message.Commands
{
    public record SendMessageCommand(CreateMessageDto Message) : IRequest<GeneralMessage>;

}
