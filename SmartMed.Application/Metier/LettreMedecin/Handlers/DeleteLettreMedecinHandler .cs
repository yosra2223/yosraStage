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
    public class DeleteLettreMedecinHandler : IRequestHandler<DeleteLettreMedecinCommand, bool>
    {
        private readonly ILettreMedecinService _service;

        public DeleteLettreMedecinHandler(ILettreMedecinService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(DeleteLettreMedecinCommand request, CancellationToken cancellationToken)
        {
            return await _service.DeleteLettreAsync(request.Id);
        }
    }
}