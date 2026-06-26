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
    public class CreateBilanCommandHandler : IRequestHandler<CreateBilanCommand, int>
    {
        private readonly IPatientBilanService _service;

        public CreateBilanCommandHandler(IPatientBilanService service)
        {
            _service = service;
        }

        public async Task<int> Handle(CreateBilanCommand request, CancellationToken ct)
        {
            return await _service.CreateAsync(request.Dto, request.User, ct);
        }
    }
}
