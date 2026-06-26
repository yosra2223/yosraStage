using MediatR;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class CreatePatientAllergieHandler : IRequestHandler<CreatePatientAllergieCommand, int>
    {
        private readonly IPatientAllergieRepository _repo;

        public CreatePatientAllergieHandler(IPatientAllergieRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Allergie;

            // Crée l'objet attendu par le repository
            var entity = new GeneralPatientAllergie
            {
                IdPatient = dto.IdPatient,
                NomPatient = dto.NomPatient,
                TypeAllergie = dto.TypeAllergie,
                Substance = dto.Substance,
                Reaction = dto.Reaction,
                Gravite = dto.Gravite
            };

            await _repo.CreateAsync(entity);

            return entity.Id;
        }
    }
}
