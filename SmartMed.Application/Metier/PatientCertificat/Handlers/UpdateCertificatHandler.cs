using MediatR;
using SmartMed.Application.Metier.PatientCertificat.Commands;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientCertificat.Handlers
{
    public class UpdateCertificatHandler : IRequestHandler<UpdateCertificatCommand>
    {
        private readonly IPatientCertificatService _service;

        public UpdateCertificatHandler(IPatientCertificatService service)
        {
            _service = service;
        }

        public async Task Handle(UpdateCertificatCommand request, CancellationToken cancellationToken)
        {
            var certificat = await _service.GetByIdAsync(request.Id);
            if (certificat == null)
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.NotFound,
                    $"Certificat {request.Id} introuvable."
                );

            certificat.TypeCertificat = request.Dto.TypeCertificat;
            certificat.DocumentPath = request.Dto.DocumentPath;

            await _service.UpdateAsync(certificat);
        }
    }


}
