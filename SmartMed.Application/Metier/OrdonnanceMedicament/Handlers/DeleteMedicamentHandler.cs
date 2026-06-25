using MediatR;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.OrdonnanceMedicament.Commands;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Handlers
{
    public class DeleteMedicamentHandler
          : IRequestHandler<DeleteMedicamentCommand, bool>
    {
        private readonly IOrdonnanceMedicamentService _service;
        private readonly ILogger<DeleteMedicamentHandler> _logger;

        public DeleteMedicamentHandler(IOrdonnanceMedicamentService service, ILogger<DeleteMedicamentHandler> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteMedicamentCommand request, CancellationToken ct)
        {
            var success = await _service.DeleteMedicamentAsync(request.Id, ct);
            if (success)
                _logger.LogInformation("Médicament {MedId} supprimé", request.Id);

            return success;
        }
    }
}
