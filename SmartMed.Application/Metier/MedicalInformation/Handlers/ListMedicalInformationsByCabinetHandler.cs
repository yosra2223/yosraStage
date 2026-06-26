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
        /// Handler CQRS pour lister les informations médicales d’un cabinet.
        /// Délègue la logique métier au service IMedicalInformationService.
        /// </summary>
        public class ListMedicalInformationsByCabinetHandler : IRequestHandler<ListMedicalInformationsByCabinetQuery, IReadOnlyList<MedicalInformationDto>>
        {
            private readonly IMedicalInformationService _service;

            public ListMedicalInformationsByCabinetHandler(IMedicalInformationService service)
            {
                _service = service;
            }

            public async Task<IReadOnlyList<MedicalInformationDto>> Handle(ListMedicalInformationsByCabinetQuery request, CancellationToken cancellationToken)
            {
                // Ici, on délègue toute la logique métier au service
                return await _service.ListByCabinetAsync(request.IdCabinet, cancellationToken);
            }
        }
    



}
