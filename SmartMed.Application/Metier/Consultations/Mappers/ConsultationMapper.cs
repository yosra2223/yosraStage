using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Domain.Entities.Audit;
using SmartMed.Application.Metier.Consultations.Commands;

namespace SmartMed.Application.Metier.Consultations.Mappers
{
    public static class ConsultationMapper
    {
        //  Mapping vers DTO général
        public static GeneralConsultationDto ToDto(GeneralConsultation c) => new()
        {
            Id = c.Id,
            IdPatient = c.IdPatient,
            Doctor = c.Doctor,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            Closed = c.Closed,
            Result = c.Result,
            RestDays = c.RestDays,
            Description = c.Description
        };

        //  Mapping vers entité depuis commande de création
        public static GeneralConsultation ToEntity(CreateConsultationCommand cmd) => new()
        {
            IdPatient = cmd.IdPatient,
            Doctor = cmd.Doctor,
            StartDate = cmd.StartDate,
            EndDate = cmd.EndDate,
            Closed = cmd.Closed,
            Result = cmd.Result,
            RestDays = cmd.RestDays,
            Description = cmd.Description
        };

        // 🔁 Mise à jour d'une entité existante depuis commande
        public static void UpdateEntity(GeneralConsultation entity, UpdateConsultationCommand cmd)
        {
            entity.IdPatient = cmd.IdPatient;
            entity.Doctor = cmd.Doctor;
            entity.StartDate = cmd.StartDate;
            entity.EndDate = cmd.EndDate;
            entity.Closed = cmd.Closed;
            entity.Result = cmd.Result;
            entity.RestDays = cmd.RestDays;
            entity.Description = cmd.Description;
        }

        //  Mapping vers DTO de statistiques
        public static ConsultationStatsDto ToStatsDto(int total, int closed, int open, string? filter = null) => new()
        {
            TotalConsultations = total,
            ClosedConsultations = closed,
            OpenConsultations = open,
            FilterApplied = filter
        };

        //  Mapping vers log de correction
        public static FixLogDto ToFixLog(GeneralConsultation c, string message) => new()
        {
            ConsultationId = c.Id,
            Message = message,
            Timestamp = DateTime.UtcNow
        };
    }
}
