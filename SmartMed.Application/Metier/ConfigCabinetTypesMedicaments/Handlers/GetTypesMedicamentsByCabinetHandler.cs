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
    public class GetTypesMedicamentsByCabinetHandler
      : IRequestHandler<GetTypesMedicamentsByCabinetQuery, IEnumerable<TypeMedicamentDto>>
    {
        private readonly ITypeMedicamentService _service;

        public GetTypesMedicamentsByCabinetHandler(ITypeMedicamentService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<TypeMedicamentDto>> Handle(GetTypesMedicamentsByCabinetQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByCabinetAsync(request.IdCabinet);
        }
    }

}
