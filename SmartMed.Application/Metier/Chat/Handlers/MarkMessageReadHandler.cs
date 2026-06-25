using MediatR;
using SmartMed.Application.Metier.Chat.Commands;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMedIA.Application.Metier.Chat.Exceptions;

namespace SmartMedIA.Application.Metier.Chat.Handlers
{
    public class MarkMessageReadHandler : IRequestHandler<MarkMessageReadCommand, Unit>
    {
        private readonly IChatService _chatService;

        public MarkMessageReadHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Unit> Handle(MarkMessageReadCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _chatService.MarkMessageReadAsync(request.IdMessage, request.IdMedecinReader);
                return Unit.Value;
            }
            catch (MessageNotFoundException ex)
            {
                throw new ChatException(ChatErrorCode.MessageNotFound, ex.Message);
            }
        }
    }
}
