using MediatR;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Application.Metier.LettreMedecin.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Handlers
{
    public class GetLettresByPatientHandler
        : IRequestHandler<GetLettresByPatientQuery, IEnumerable<LettreMedecinDto>>
    {
        private readonly ILettreMedecinService _service;

        public GetLettresByPatientHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<LettreMedecinDto>> Handle(
            GetLettresByPatientQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetLettresByPatientAsync(request.IdPatient);
        }
    }
}
