using MediatR;
using SmartMed.Application.Metier.Message.Commands;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Message.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Handlers
{
    public class DeleteMessageHandler : IRequestHandler<DeleteMessageCommand, bool>
    {
        private readonly IMessageService _service;

        public DeleteMessageHandler(IMessageService service) => _service = service;

        public async Task<bool> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.DeleteMessageAsync(request.MessageId);
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.MessageNotFound)
            {
                return false;
            }
        }
    }


}
