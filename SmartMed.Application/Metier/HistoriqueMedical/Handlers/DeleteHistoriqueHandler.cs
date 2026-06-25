using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.Commands.SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace SmartMed.Application.Metier.HistoriqueMedical.Handlers
    {
        public class DeleteHistoriqueHandler
            : IRequestHandler<DeleteHistoriqueCommand, Unit>
        {
            private readonly IHistoriqueMedicalService _service;

            public DeleteHistoriqueHandler(IHistoriqueMedicalService service)
            {
                _service = service;
            }

            public async Task<Unit> Handle(
                DeleteHistoriqueCommand request,
                CancellationToken cancellationToken)
            {
                await _service.DeleteAsync(request.Id);
                return Unit.Value;
            }
        }
    }


