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
    public class BlockMedecinHandler : IRequestHandler<BlockMedecinCommand, Unit>
    {
        private readonly IChatService _chatService;

        public BlockMedecinHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Unit> Handle(BlockMedecinCommand request, CancellationToken cancellationToken)
        {
            await _chatService.BlockMedecinAsync(request.IdMedecinSource, request.IdMedecinTarget, request.Motif);
            return Unit.Value;
        }
    }
}
