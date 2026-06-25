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
    public class DeleteMessageBySourceHandler : IRequestHandler<DeleteMessageBySourceCommand, Unit>
    {
        private readonly IChatService _chatService;

        public DeleteMessageBySourceHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Unit> Handle(DeleteMessageBySourceCommand request, CancellationToken cancellationToken)
        {
            await _chatService.DeleteMessageBySourceAsync(request.IdMessage, request.IdMedecinSource);
            return Unit.Value;
        }
    }
}
