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
    public class UpdateConsultationHandler : IRequestHandler<UpdateConsultationCommand>
    {
        private readonly IPatientConsultationService _service;

        public UpdateConsultationHandler(IPatientConsultationService service)
        {
            _service = service;
        }

        public async Task Handle(UpdateConsultationCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id, request.Motif, request.Conclusion, cancellationToken);
        }
    }
}
