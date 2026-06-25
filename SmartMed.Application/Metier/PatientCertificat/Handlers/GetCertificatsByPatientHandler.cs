using MediatR;
using SmartMed.Application.Metier.PatientCertificat.DTOs;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Application.Metier.PatientCertificat.Queries;

namespace SmartMed.Application.Metier.PatientCertificat.Handlers
{
    public class GetCertificatsByPatientHandler : IRequestHandler<GetCertificatsByPatientQuery, IEnumerable<CertificatDto>>
    {
        private readonly IPatientCertificatService _service;

        public GetCertificatsByPatientHandler(IPatientCertificatService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<CertificatDto>> Handle(GetCertificatsByPatientQuery request, CancellationToken cancellationToken)
        {
            var certificats = await _service.GetByPatientAsync(request.IdPatient);

            if (certificats == null || !certificats.Any())
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.NotFound,
                    $"Aucun certificat trouvé pour le patient {request.IdPatient}."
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
