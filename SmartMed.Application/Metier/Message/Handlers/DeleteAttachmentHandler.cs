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
    public class DeleteAttachmentHandler : IRequestHandler<DeleteAttachmentCommand, bool>
    {
        private readonly IMessageService _service;

        public DeleteAttachmentHandler(IMessageService service) => _service = service;

        public async Task<bool> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.DeleteAttachmentAsync(request.MessageId, request.AttachmentId);
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.AttachmentNotFound)
            {
                return false;
            }
        }
    }


}
