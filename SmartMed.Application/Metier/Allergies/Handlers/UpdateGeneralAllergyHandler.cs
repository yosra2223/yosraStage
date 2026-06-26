using MediatR;
using SmartMed.Application.Metier.Allergies.Commands;
using SmartMed.Application.Metier.Allergies.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Handlers
{

 
        public class UpdateGeneralAllergyHandler : IRequestHandler<UpdateGeneralAllergyCommand, bool>
        {
            private readonly IGeneralAllergyService _service;

            public UpdateGeneralAllergyHandler(IGeneralAllergyService service)
            {
                _service = service;
            }

            public async Task<bool> Handle(UpdateGeneralAllergyCommand request, CancellationToken ct)
            {
                await _service.UpdateAsync(request.Id, request.Dto, request.User, ct);
                return true;
            }
        }
    

}


