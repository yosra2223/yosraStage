using MediatR;
using SmartMedIA.Application.Metier.Chat.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.Chat.Queries
{
    public record GetUnreadMessagesQuery(int IdMedecinDest)
        : IRequest<IEnumerable<ChatMessageDto>>;
}
