using MediatR;
using SmartMed.Application.Metier.ConsultationPatient.Commands;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Handlers
{
    public class DeleteConsultationHandler : IRequestHandler<DeleteConsultationCommand>
    {
        private readonly IPatientConsultationService _service;

        public DeleteConsultationHandler(IPatientConsultationService service)
        {
            _service = service;
        }

        public async Task Handle(DeleteConsultationCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id, cancellationToken);
        }
    }
}
