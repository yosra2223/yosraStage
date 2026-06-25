using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Handlers
{
    public class GetTypeMedicamentByIdHandler
     : IRequestHandler<GetTypeMedicamentByIdQuery, TypeMedicamentDto>
    {
        private readonly ITypeMedicamentService _service;

        public GetTypeMedicamentByIdHandler(ITypeMedicamentService service)
        {
            _service = service;
        }

        public async Task<TypeMedicamentDto> Handle(GetTypeMedicamentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }

}
