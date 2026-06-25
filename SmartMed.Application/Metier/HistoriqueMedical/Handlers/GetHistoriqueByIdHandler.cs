using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Application.Metier.HistoriqueMedical.Queries;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace SmartMed.Application.Metier.HistoriqueMedical.Handlers
    {
        public class GetHistoriqueByIdHandler
            : IRequestHandler<GetHistoriqueByIdQuery, GeneralPatientHistoriqueMedical>
        {
            private readonly IHistoriqueMedicalService _service;

            public GetHistoriqueByIdHandler(IHistoriqueMedicalService service)
            {
                _service = service;
            }

            public async Task<GeneralPatientHistoriqueMedical> Handle(
                GetHistoriqueByIdQuery request,
                CancellationToken cancellationToken)
            {
                var entity = await _service.GetByIdAsync(request.Id);

                if (entity == null)
                    throw new KeyNotFoundException("Historique médical introuvable");

                return entity;
            }
        }
    }

