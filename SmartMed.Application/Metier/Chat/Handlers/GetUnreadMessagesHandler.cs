using MediatR;
using SmartMed.Application.Metier.Chat.Queries;
using SmartMedIA.Application.Metier.Chat.DTOs;
using SmartMed.Application.Metier.Chat.Interfaces;

namespace SmartMed.Application.Metier.Chat.Handlers
{
    public class GetUnreadMessagesHandler
        : IRequestHandler<GetUnreadMessagesQuery, IEnumerable<ChatMessageDto>>
    {
        private readonly IChatService _chatService;

        public GetUnreadMessagesHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<IEnumerable<ChatMessageDto>> Handle(GetUnreadMessagesQuery request, CancellationToken cancellationToken)
        {
            return await _chatService.GetUnreadMessagesAsync(request.IdMedecinDest);
        }
    }
}
