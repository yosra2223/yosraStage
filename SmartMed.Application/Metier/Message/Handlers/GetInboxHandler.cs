using MediatR;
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
    public class GetInboxHandler : IRequestHandler<GetInboxQuery, IEnumerable<GeneralMessage>>
    {
        private readonly IMessageService _service;

        public GetInboxHandler(IMessageService service) => _service = service;

        public async Task<IEnumerable<GeneralMessage>> Handle(GetInboxQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetInboxAsync(request.IdDestinataire, request.Statut, request.Priorite);
        }
    }

}
