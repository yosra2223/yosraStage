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

        public class GetGeneralMedicamentByIdHandler : IRequestHandler<GetGeneralMedicamentByIdQuery, GeneralMedicamentDto?>
        {
            private readonly IGeneralMedicamentService _service;

            public GetGeneralMedicamentByIdHandler(IGeneralMedicamentService service)
            {
                _service = service;
            }

            public async Task<GeneralMedicamentDto?> Handle(GetGeneralMedicamentByIdQuery request, CancellationToken cancellationToken)
            {
                return await _service.GetByIdAsync(request.Id, cancellationToken);
            }
        }
    

}
