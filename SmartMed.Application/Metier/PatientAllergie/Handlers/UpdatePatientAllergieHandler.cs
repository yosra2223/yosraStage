using MediatR;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Handlers
{
    public class UpdatePatientAllergieHandler
       : IRequestHandler<UpdatePatientAllergieCommand, bool>
    {
        private readonly IPatientAllergieRepository _service;

        public UpdatePatientAllergieHandler(IPatientAllergieRepository service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdatePatientAllergieCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Récupérer l'allergie via le service
            var entity = await _service.GetByIdAsync(request.Id);

            if (entity == null)
                return false;

            // 2️⃣ Mise à jour
            entity.TypeAllergie = request.TypeAllergie;
            entity.Substance = request.Substance;
            entity.Reaction = request.Reaction;
            entity.Gravite = request.Gravite;
            entity.NomPatient = request.NomPatient;

            // 3️⃣ Sauvegarde
            await _service.UpdateAsync(entity);

            return true;
        }
    }
}
