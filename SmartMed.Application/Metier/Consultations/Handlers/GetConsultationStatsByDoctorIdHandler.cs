using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Consultations.Handlers
{
    public class GetConsultationStatsByDoctorIdHandler
     : IRequestHandler<GetConsultationStatsByDoctorIdQuery, ConsultationStatsDto>
    {
        private readonly IConsultationService _repo;

        public GetConsultationStatsByDoctorIdHandler(IConsultationService repo)
        {
            _repo = repo;
        }

        public async Task<ConsultationStatsDto> Handle(GetConsultationStatsByDoctorIdQuery request, CancellationToken cancellationToken)
        {
            var consultations = await _repo.GetByDoctorAsync(request.DoctorId);
            var doctorName = await _repo.GetDoctorNameAsync(request.DoctorId);

            if (!consultations.Any())
                throw new ConsultationNotFoundException(request.DoctorId, $"Aucune consultation trouvée pour le médecin #{request.DoctorId}");

            return new ConsultationStatsDto
            {
                FilterApplied = $"DoctorId:{request.DoctorId}",
                DoctorName = doctorName,
                TotalConsultations = consultations.Count,
                ClosedConsultations = consultations.Count(c => c.Closed),
                OpenConsultations = consultations.Count(c => !c.Closed),
                Doublons = consultations.GroupBy(c => new { c.IdPatient, c.StartDate }).Count(g => g.Count() > 1),
                ClosedWithoutEndDate = consultations.Count(c => c.Closed && c.EndDate == null),
                OpenWithBadEndDate = consultations.Count(c => !c.Closed && c.EndDate != null && c.EndDate < c.StartDate),
                BadRestDays = consultations.Count(c => c.RestDays < 0 || (c.Closed && c.RestDays == 0))
            };
        }
    }

}


