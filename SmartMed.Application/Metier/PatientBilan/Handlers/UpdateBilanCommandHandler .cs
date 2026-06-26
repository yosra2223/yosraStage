using MediatR;
using SmartMed.Application.Metier.PatientBilan.Commands;
using SmartMed.Application.Metier.PatientBilan.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Handlers
{
    public class UpdateBilanCommandHandler : IRequestHandler<UpdateBilanCommand, bool>
    {
        private readonly IPatientBilanService _service;

        public UpdateBilanCommandHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdateBilanCommand request, CancellationToken ct)
        {
            await _service.UpdateAsync(request.Id, request.Dto, request.User, ct);
            return true;
        }
    }

}
