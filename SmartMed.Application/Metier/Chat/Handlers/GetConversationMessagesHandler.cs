using MediatR;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMed.Application.Metier.Chat.Queries;
using SmartMedIA.Application.Metier.Chat.DTOs;

namespace SmartMedIA.Application.Metier.Chat.Handlers
{
    public class GetConversationMessagesHandler
        : IRequestHandler<GetConversationMessagesQuery, IEnumerable<ChatMessageDto>>
    {
        private readonly IChatService _repo;

        public GetConversationMessagesHandler(IChatService repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ChatMessageDto>> Handle(GetConversationMessagesQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetConversationMessagesAsync(request.IdConversation);
        }
    }
}
