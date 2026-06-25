using MediatR;
using SmartMed.Application.Metier.Chat.Commands;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMedIA.Application.Metier.Chat.Exceptions;

namespace SmartMedIA.Application.Metier.Chat.Handlers
{
    public class SendMessageHandler : IRequestHandler<SendMessageCommand, long>
    {
        private readonly IChatService _chatService;

        public SendMessageHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<long> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Appel au service métier
                var idMessage = await _chatService.SendMessageAsync(request.Dto);
                return idMessage;
            }
            catch (ChatBlockedException ex)
            {
                // Gestion spécifique du blocage
                throw new ChatException(ChatErrorCode.ChatBlocked, ex.Message);
            }
            catch (Exception ex)
            {
                // Gestion générique
                throw new ChatException(ChatErrorCode.DatabaseError, $"Erreur lors de l'envoi du message : {ex.Message}");
            }
        }
    }
}
