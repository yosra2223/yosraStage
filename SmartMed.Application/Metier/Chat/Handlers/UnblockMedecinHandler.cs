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
    public class UnblockMedecinHandler : IRequestHandler<UnblockMedecinCommand, Unit>
    {
        private readonly IChatService _chatService;

        public UnblockMedecinHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Unit> Handle(UnblockMedecinCommand request, CancellationToken cancellationToken)
        {
            await _chatService.UnblockMedecinAsync(request.IdMedecinSource, request.IdMedecinTarget);
            return Unit.Value;
        }
    }
}
