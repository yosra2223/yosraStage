using MediatR;
using SmartMed.Application.Metier.Medicaments.Commands;
using SmartMed.Application.Metier.Medicaments.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Handlers
{
   
        public class CreateGeneralMedicamentHandler : IRequestHandler<CreateGeneralMedicamentCommand, int>
        {
            private readonly IGeneralMedicamentService _service;

            public CreateGeneralMedicamentHandler(IGeneralMedicamentService service)
            {
                _service = service;
            }

            public async Task<int> Handle(CreateGeneralMedicamentCommand request, CancellationToken cancellationToken)
            {
                return await _service.CreateAsync(request.Dto, request.User, cancellationToken);
            }
        }
    

}
