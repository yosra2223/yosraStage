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
    public class MarkMessageAsReadHandler : IRequestHandler<MarkMessageAsReadCommand, bool>
    {
        private readonly IMessageService _service;

        public MarkMessageAsReadHandler(IMessageService service) => _service = service;

        public async Task<bool> Handle(MarkMessageAsReadCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.MarkAsReadAsync(request.MessageId);
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.MessageNotFound)
            {
                return false;
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.MessageAlreadyRead)
            {
                return true; // déjà lu
            }
        }
    }


}
