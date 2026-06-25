
using MediatR;
using SmartMed.Application.Metier.PatientCertificat.Commands;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Domain.Entities.DataMetier;


namespace SmartMed.Application.Metier.PatientCertificat.Handlers
{
 

    public class CreateCertificatHandler : IRequestHandler<CreateCertificatCommand, long>
    {
        private readonly IPatientCertificatService _service;

        public CreateCertificatHandler(IPatientCertificatService service)
        {
            _service = service;
        }

        public async Task<long> Handle(CreateCertificatCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto;

                var certificat = new GeneralPatientCertificat
                {
                    IdPatient = dto.IdPatient,
                    IdMedecin = dto.IdMedecin,
                    NomPatient = dto.NomPatient,
                    NomMedecin = dto.NomMedecin,
                    DateCertificat = DateOnly.FromDateTime(dto.DateCertificat), // conversion DateTime -> DateOnly
                    TypeCertificat = dto.TypeCertificat,
                    DocumentPath = dto.DocumentPath
                };

                return await _service.CreateAsync(certificat);
            }
            catch (Exception ex)
            {
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.DatabaseError,
                    $"Erreur lors de la création du certificat : {ex.Message}"
                );
            }
        }
    }

}
