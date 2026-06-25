using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Handlers
{
    public class DeleteTraitmentTypeHandler
    : IRequestHandler<DeleteTraitmentTypeCommand, bool>
    {
        private readonly ITraitmentTypeService _service;

        public DeleteTraitmentTypeHandler(ITraitmentTypeService service)
            => _service = service;

        public async Task<bool> Handle(DeleteTraitmentTypeCommand request, CancellationToken cancellationToken)
        {
            var success = await _service.DeleteAsync(request.Id);

            if (!success)
                throw new Exception($"Service {request.Id} introuvable.");

            return true;
        }
    }

}
