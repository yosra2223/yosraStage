using MediatR;
using SmartMed.Application.Metier.LettreMedecin.Commands;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Handlers
{
    public class UpdateLettreMedecinHandler : IRequestHandler<UpdateLettreMedecinCommand, bool>
    {
        private readonly ILettreMedecinService _service;

        public UpdateLettreMedecinHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdateLettreMedecinCommand request, CancellationToken cancellationToken)
        {
            return await _service.UpdateLettreAsync(request.Id, request.Lettre);
        }
    }
}