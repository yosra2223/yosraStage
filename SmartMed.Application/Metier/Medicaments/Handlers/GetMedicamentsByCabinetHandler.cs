using MediatR;
using SmartMed.Application.Metier.Medicaments.DTOs;
using SmartMed.Application.Metier.Medicaments.Interfaces;
using SmartMed.Application.Metier.Medicaments.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Handlers
{
 
        public class GetMedicamentsByCabinetHandler : IRequestHandler<GetMedicamentsByCabinetQuery, IReadOnlyList<GeneralMedicamentDto>>
        {
            private readonly IGeneralMedicamentService _service;

            public GetMedicamentsByCabinetHandler(IGeneralMedicamentService service)
            {
                _service = service;
            }

            public async Task<IReadOnlyList<GeneralMedicamentDto>> Handle(GetMedicamentsByCabinetQuery request, CancellationToken cancellationToken)
            {
                return await _service.GetByCabinetAsync(request.IdCabinet, cancellationToken);
            }
        }
    

}
