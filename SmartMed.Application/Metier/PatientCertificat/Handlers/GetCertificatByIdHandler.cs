using MediatR;
using SmartMed.Application.Metier.PatientCertificat.DTOs;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Application.Metier.PatientCertificat.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientCertificat.Handlers
{
    public class GetCertificatByIdHandler : IRequestHandler<GetCertificatByIdQuery, CertificatDto?>
    {
        private readonly IPatientCertificatService _service;

        public GetCertificatByIdHandler(IPatientCertificatService service)
        {
            _service = service;
        }

        public async Task<CertificatDto?> Handle(GetCertificatByIdQuery request, CancellationToken cancellationToken)
        {
            var certificat = await _service.GetByIdAsync(request.Id);

            if (certificat == null)
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.NotFound,
                    $"Certificat {request.Id} introuvable."
                );

            return new CertificatDto(
                certificat.Id,
                certificat.IdPatient,
                certificat.IdMedecin ?? 0, // int? -> int
                certificat.NomPatient,
                certificat.NomMedecin,
                certificat.DateCertificat.HasValue
                    ? certificat.DateCertificat.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.MinValue, // DateOnly? -> DateTime
                certificat.TypeCertificat,
                certificat.DocumentPath
            );
        }
    }


}
