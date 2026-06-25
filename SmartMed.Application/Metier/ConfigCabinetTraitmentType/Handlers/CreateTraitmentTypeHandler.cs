using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Handlers
{
    public class CreateTraitmentTypeHandler
      : IRequestHandler<CreateTraitmentTypeCommand, int>
    {
        private readonly ITraitmentTypeService _service;

        public CreateTraitmentTypeHandler(ITraitmentTypeService service)
            => _service = service;

        public async Task<int> Handle(CreateTraitmentTypeCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateAsync(request);
        }
    }

}
