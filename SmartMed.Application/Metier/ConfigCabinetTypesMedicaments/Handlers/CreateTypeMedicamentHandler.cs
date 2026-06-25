using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Handlers
{
    public class CreateTypeMedicamentHandler
    : IRequestHandler<CreateTypeMedicamentCommand, int>
    {
        private readonly ITypeMedicamentService _service;

        public CreateTypeMedicamentHandler(ITypeMedicamentService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateTypeMedicamentCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateAsync(request);
        }
    }

}
