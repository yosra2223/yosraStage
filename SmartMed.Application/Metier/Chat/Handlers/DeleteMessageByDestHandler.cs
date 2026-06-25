using MediatR;
using SmartMed.Application.Metier.Chat.Commands;
using SmartMed.Application.Metier.Chat.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Handlers
{
    public class DeleteMessageByDestHandler : IRequestHandler<DeleteMessageByDestCommand, Unit>
    {
        private readonly IChatService _chatService;

        public DeleteMessageByDestHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Unit> Handle(DeleteMessageByDestCommand request, CancellationToken cancellationToken)
        {
            await _chatService.DeleteMessageByDestAsync(request.IdMessage, request.IdMedecinDest);
            return Unit.Value;
        }
    }
}
