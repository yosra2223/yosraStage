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
  
        public class UpdateGeneralMedicamentHandler : IRequestHandler<UpdateGeneralMedicamentCommand, bool>
        {
            private readonly IGeneralMedicamentService _service;

            public UpdateGeneralMedicamentHandler(IGeneralMedicamentService service)
            {
                _service = service;
            }

            public async Task<bool> Handle(UpdateGeneralMedicamentCommand request, CancellationToken cancellationToken)
            {
                return await _service.UpdateAsync(request.Id, request.Dto, request.User, cancellationToken);
            }
        }
    

}
