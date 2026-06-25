using MediatR;
using SmartMed.Application.Metier.Chat.Queries;
using SmartMedIA.Application.Metier.Chat.DTOs;
using SmartMed.Application.Metier.Chat.Interfaces;

namespace SmartMed.Application.Metier.Chat.Handlers
{
    public class GetNotificationsHandler
        : IRequestHandler<GetNotificationsQuery, IEnumerable<NotificationDto>>
    {
        private readonly IChatService _chatService;

        public GetNotificationsHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<IEnumerable<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
        {
            return await _chatService.GetNotificationsAsync(request.IdMedecinDest);
        }
    }
}
