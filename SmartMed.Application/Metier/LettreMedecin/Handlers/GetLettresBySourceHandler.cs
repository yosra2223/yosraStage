using MediatR;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Application.Metier.LettreMedecin.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Handlers
{
    public class GetLettresBySourceHandler
        : IRequestHandler<GetLettresBySourceQuery, IEnumerable<LettreMedecinDto>>
    {
        private readonly ILettreMedecinService _service;

        public GetLettresBySourceHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<LettreMedecinDto>> Handle(
            GetLettresBySourceQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetLettresBySourceAsync(request.IdMedecinSource);
        }
    }
}
