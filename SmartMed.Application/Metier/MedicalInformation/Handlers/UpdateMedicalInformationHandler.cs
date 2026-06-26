using MediatR;
using SmartMed.Application.Metier.MedicalInformation.Commands;
using SmartMed.Application.Metier.MedicalInformation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Handlers
{

        /// <summary>
        /// Handler CQRS pour mettre à jour une information médicale.
        /// Délègue la logique métier au service IMedicalInformationService.
        /// </summary>
        public class UpdateMedicalInformationHandler : IRequestHandler<UpdateMedicalInformationCommand, Unit>
        {
            private readonly IMedicalInformationService _service;

            public UpdateMedicalInformationHandler(IMedicalInformationService service)
            {
                _service = service;
            }

            public async Task<Unit> Handle(UpdateMedicalInformationCommand request, CancellationToken cancellationToken)
            {
                await _service.UpdateAsync(
                    new DTOs.CreateUpdateMedicalInformationDto
                    {
                        Label = request.Label,
                        IdCabinet = request.IdCabinet
                    },
                    request.Id,
                    user: null, // tu peux passer l’utilisateur connecté si nécessaire
                    ct: cancellationToken
                );

                return Unit.Value;
            }
        }
    




}
