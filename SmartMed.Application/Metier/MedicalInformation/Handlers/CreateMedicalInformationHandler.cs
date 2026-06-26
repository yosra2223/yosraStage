using AutoMapper;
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
        /// Handler CQRS pour créer une information médicale.
        /// Délègue la logique métier au service IMedicalInformationService.
        /// </summary>
        public class CreateMedicalInformationHandler : IRequestHandler<CreateMedicalInformationCommand, int>
        {
            private readonly IMedicalInformationService _service;

            public CreateMedicalInformationHandler(IMedicalInformationService service)
            {
                _service = service;
            }

            public async Task<int> Handle(CreateMedicalInformationCommand request, CancellationToken cancellationToken)
            {
                // Ici, on délègue toute la logique métier au service
                return await _service.CreateAsync(
                    new DTOs.CreateUpdateMedicalInformationDto
                    {
                        Label = request.Label,
                        IdCabinet = request.IdCabinet
                    },
                    user: null, // tu peux passer l’utilisateur connecté si nécessaire
                    ct: cancellationToken
                );
            }
        }
    


}
