using MediatR;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Application.Metier.LettreMedecin.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Handlers
{
    public class GetLettreByIdHandler : IRequestHandler<GetLettreByIdQuery, LettreMedecinDto?>
    {
        private readonly ILettreMedecinService _service;

        public GetLettreByIdHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<LettreMedecinDto?> Handle(GetLettreByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetLettreByIdAsync(request.Id);
        }
    }
}
