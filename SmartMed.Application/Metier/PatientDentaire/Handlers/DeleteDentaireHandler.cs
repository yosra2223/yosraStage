using MediatR;
using SmartMed.Application.Metier.PatientDentaire.Commands;
using SmartMed.Application.Metier.PatientDentaire.Exceptions;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Handlers
{
    public class DeleteDentaireHandler : IRequestHandler<DeleteDentaireCommand>
    {
        private readonly IPatientDentaireService _service;

        public DeleteDentaireHandler(IPatientDentaireService service)
        {
            _service = service;
        }

        public async Task Handle(DeleteDentaireCommand request, CancellationToken cancellationToken)
        {
            var acte = await _service.GetByIdAsync(request.Id);
            if (acte == null)
                throw new PatientDentaireException(PatientDentaireErrorCode.NotFound, $"Acte dentaire {request.Id} introuvable.");

            await _service.DeleteAsync(acte);
        }
    }

}
