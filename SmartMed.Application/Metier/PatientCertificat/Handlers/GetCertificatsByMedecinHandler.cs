using MediatR;
using SmartMed.Application.Metier.PatientCertificat.DTOs;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Application.Metier.PatientCertificat.Queries;

namespace SmartMed.Application.Metier.PatientCertificat.Handlers
{
    public class GetCertificatsByMedecinHandler : IRequestHandler<GetCertificatsByMedecinQuery, IEnumerable<CertificatDto>>
    {
        private readonly IPatientCertificatService _service;

        public GetCertificatsByMedecinHandler(IPatientCertificatService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<CertificatDto>> Handle(GetCertificatsByMedecinQuery request, CancellationToken cancellationToken)
        {
            var certificats = await _service.GetByMedecinAsync(request.IdMedecin);

            if (certificats == null || !certificats.Any())
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.NotFound,
                    $"Aucun certificat trouvé pour le médecin {request.IdMedecin}."
                );

            return certificats.Select(c => new CertificatDto(
                c.Id,
                c.IdPatient,                          // int direct
                c.IdMedecin ?? 0,                     // int? -> int
                c.NomPatient,
                c.NomMedecin,
                c.DateCertificat.HasValue
                    ? c.DateCertificat.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.MinValue,              // DateOnly? -> DateTime
                c.TypeCertificat,
                c.DocumentPath
            ));
        }
    }
}
