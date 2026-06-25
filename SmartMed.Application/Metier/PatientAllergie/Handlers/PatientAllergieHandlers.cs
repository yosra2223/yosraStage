using MediatR;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class PatientAllergieHandlers : 
        IRequestHandler<CreatePatientAllergieCommand, long>,
        IRequestHandler<UpdatePatientAllergieCommand>,
        IRequestHandler<DeletePatientAllergieCommand>,
        IRequestHandler<GetPatientAllergieByIdQuery, PatientAllergieDto>,
        IRequestHandler<GetPatientAllergiesByPatientQuery, IEnumerable<PatientAllergieDto>>
    {
        private readonly IPatientAllergieService _service;

        public PatientAllergieHandlers(IPatientAllergieService service) => _service = service;

        public async Task<long> Handle(CreatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            var allergie = new GeneralPatientAllergie {
                IdPatient = request.Dto.IdPatient,
                NomPatient = request.Dto.NomPatient,
                TypeAllergie = request.Dto.TypeAllergie,
                Substance = request.Dto.Substance,
                Reaction = request.Dto.Reaction,
                Gravite = request.Dto.Gravite
            };
            return await _service.CreateAsync(allergie);
        }

        public async Task Handle(UpdatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            var existing = await _service.GetByIdAsync(request.Id);
            if (existing == null) throw new PatientAllergieException(404, "Allergie introuvable");

            existing.NomPatient = request.Dto.NomPatient;
            existing.TypeAllergie = request.Dto.TypeAllergie;
            existing.Substance = request.Dto.Substance;
            existing.Reaction = request.Dto.Reaction;
            existing.Gravite = request.Dto.Gravite;

            await _service.UpdateAsync(existing);
        }

        public async Task Handle(DeletePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(request.Id);
        }

        public async Task<PatientAllergieDto> Handle(GetPatientAllergieByIdQuery request, CancellationToken cancellationToken)
        {
            var existing = await _service.GetByIdAsync(request.Id);
            if (existing == null) throw new PatientAllergieException(404, "Allergie introuvable");
            
            return new PatientAllergieDto {
                Id = existing.Id,
                IdPatient = existing.IdPatient,
                NomPatient = existing.NomPatient,
                TypeAllergie = existing.TypeAllergie,
                Substance = existing.Substance,
                Reaction = existing.Reaction,
                Gravite = existing.Gravite
            };
        }

        public async Task<IEnumerable<PatientAllergieDto>> Handle(GetPatientAllergiesByPatientQuery request, CancellationToken cancellationToken)
        {
            var allergies = await _service.GetByPatientAsync(request.IdPatient);
            return allergies.Select(a => new PatientAllergieDto {
                Id = a.Id,
                IdPatient = a.IdPatient,
                NomPatient = a.NomPatient,
                TypeAllergie = a.TypeAllergie,
                Substance = a.Substance,
                Reaction = a.Reaction,
                Gravite = a.Gravite
            }).ToList();
        }
    }
}
