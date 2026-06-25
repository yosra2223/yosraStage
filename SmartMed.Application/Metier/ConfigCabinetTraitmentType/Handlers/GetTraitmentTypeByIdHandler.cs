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
    public class GetTraitmentTypeByIdHandler
         : IRequestHandler<GetTraitmentTypeByIdQuery, TraitmentTypeDto>
    {
        private readonly ITraitmentTypeService _service;

        public GetTraitmentTypeByIdHandler(ITraitmentTypeService service)
        {
            _service = service;
        }

        public async Task<TraitmentTypeDto> Handle(
            GetTraitmentTypeByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
