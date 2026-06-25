using MediatR;
using SmartMedIA.Application.Metier.Chat.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.Chat.Queries
{
    public record GetNotificationsQuery(int IdMedecinDest)
        : IRequest<IEnumerable<NotificationDto>>;
}
