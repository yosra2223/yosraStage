using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.OrdonnanceMedicament.Commands;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Handlers
{
    /// <summary>
    /// Handler pour mettre à jour un médicament lié à une ordonnance.
    /// </summary>
    public class UpdateMedicamentHandler
         : IRequestHandler<UpdateMedicamentCommand, MedicamentResponseDto?>
    {
        private readonly IOrdonnanceMedicamentService _service;
        private readonly ILogger<UpdateMedicamentHandler> _logger;
        private readonly IMapper _mapper;

        public UpdateMedicamentHandler(
            IOrdonnanceMedicamentService service,
            ILogger<UpdateMedicamentHandler> logger,
            IMapper mapper)
        {
            _service = service;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<MedicamentResponseDto?> Handle(UpdateMedicamentCommand request, CancellationToken ct)
        {
            // Mapping DTO -> Entité EF
            var entity = _mapper.Map<GeneralPatientOrdonnanceMedicament>(request.Medicament);

            // Mise à jour via service
            var success = await _service.UpdateMedicamentAsync(request.Id, entity, ct);

            if (!success)
            {
                _logger.LogWarning("Médicament {MedId} introuvable pour mise à jour", request.Id);
                return null;
            }

            _logger.LogInformation("Médicament {MedId} mis à jour", request.Id);

            // Retourne un DTO de sortie (projection de l’entité mise à jour)
            var updatedEntity = await _service.GetMedicamentByIdAsync(request.Id, ct);
            return updatedEntity != null ? _mapper.Map<MedicamentResponseDto>(updatedEntity) : null;
        }
    }
}
