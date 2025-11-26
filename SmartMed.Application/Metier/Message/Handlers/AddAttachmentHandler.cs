using MediatR;
using SmartMed.Application.Metier.Message.Commands;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Handlers
{
    public class AddAttachmentHandler : IRequestHandler<AddAttachmentCommand, GeneralMessageAttachment>
    {
        private readonly IMessageService _service;

        public AddAttachmentHandler(IMessageService service) => _service = service;

        public async Task<GeneralMessageAttachment> Handle(AddAttachmentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.AddAttachmentAsync(request.MessageId, request.Attachment);
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.MessageNotFound)
            {
                throw; // ou retourner null
            }
        }
    }


}
