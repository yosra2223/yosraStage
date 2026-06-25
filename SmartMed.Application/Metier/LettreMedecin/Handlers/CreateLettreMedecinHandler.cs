using MediatR;
using SmartMed.Application.Metier.LettreMedecin.Commands;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Handlers
{
    public class CreateLettreMedecinHandler : IRequestHandler<CreateLettreMedecinCommand, int>
    {
        private readonly ILettreMedecinService _service;

        public CreateLettreMedecinHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateLettreMedecinCommand request, CancellationToken cancellationToken)
        {
            // Appel correct du service
            return await _service.CreateLettreAsync(request.Lettre);
        }
    }
}
