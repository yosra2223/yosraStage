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
    /// Handler pour ajouter un médicament à une ordonnance existante.
    /// </summary>
    public class AddMedicamentHandler
        : IRequestHandler<AddMedicamentCommand, MedicamentResponseDto>
    {
        private readonly IOrdonnanceMedicamentService _service;
        private readonly ILogger<AddMedicamentHandler> _logger;
        private readonly IMapper _mapper;

        public AddMedicamentHandler(
            IOrdonnanceMedicamentService service,
            ILogger<AddMedicamentHandler> logger,
            IMapper mapper)
        {
            _service = service;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<MedicamentResponseDto> Handle(AddMedicamentCommand request, CancellationToken ct)
        {
            // Mapping DTO -> Entité EF
            var entity = _mapper.Map<GeneralPatientOrdonnanceMedicament>(request.Medicament);

            // Ajout via service
            var result = await _service.AddMedicamentAsync(request.IdOrdonnance, entity, ct);

            _logger.LogInformation("Médicament {MedId} ajouté à l’ordonnance {OrdId}", result.Id, result.IdOrdonnance);

            // Mapping Entité EF -> DTO de sortie
            return _mapper.Map<MedicamentResponseDto>(result);
        }
    }
}
