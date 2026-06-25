using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Queries;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Handlers
{
    public class GetAllTraitmentTypesHandler
       : IRequestHandler<GetAllTraitmentTypesQuery, IEnumerable<TraitmentTypeDto>>
    {
        private readonly ITraitmentTypeService _service;

        public GetAllTraitmentTypesHandler(ITraitmentTypeService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<TraitmentTypeDto>> Handle(
            GetAllTraitmentTypesQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetAllAsync();
        }
    }
}