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
    public class GetSentHandler : IRequestHandler<GetSentQuery, IEnumerable<GeneralMessage>>
    {
        private readonly IMessageService _service;

        public GetSentHandler(IMessageService service) => _service = service;

        public async Task<IEnumerable<GeneralMessage>> Handle(GetSentQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetSentAsync(request.IdExpediteur);
        }
    }


}
