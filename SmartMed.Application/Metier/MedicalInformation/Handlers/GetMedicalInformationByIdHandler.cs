using MediatR;
using SmartMed.Application.Metier.MedicalInformation.DTOs;
using SmartMed.Application.Metier.MedicalInformation.Interfaces;
using SmartMed.Application.Metier.MedicalInformation.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Handlers
{
  
        /// <summary>
        /// Handler CQRS pour récupérer une information médicale par Id.
        /// Délègue la logique métier au service IMedicalInformationService.
        /// </summary>
        public class GetMedicalInformationByIdHandler : IRequestHandler<GetMedicalInformationByIdQuery, MedicalInformationDto?>
        {
            private readonly IMedicalInformationService _service;

            public GetMedicalInformationByIdHandler(IMedicalInformationService service)
            {
                _service = service;
            }

            public async Task<MedicalInformationDto?> Handle(GetMedicalInformationByIdQuery request, CancellationToken cancellationToken)
            {
                // Ici, on délègue toute la logique métier au service
                return await _service.GetByIdAsync(request.Id, cancellationToken);
            }
        }
    


}
