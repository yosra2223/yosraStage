using MediatR;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Application.Metier.Message.Queries;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Handlers
{
    public class GetMessageByIdHandler : IRequestHandler<GetMessageByIdQuery, GeneralMessage?>
    {
        private readonly IMessageService _service;

        public GetMessageByIdHandler(IMessageService service) => _service = service;

        public async Task<GeneralMessage?> Handle(GetMessageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                return await _service.GetMessageByIdAsync(request.MessageId);
            }
            catch (MessageException ex) when (ex.ErrorCode == MessageErrorCode.MessageNotFound)
            {
                return null; // ou lever une exception API 404
            }
        }
    }


}
