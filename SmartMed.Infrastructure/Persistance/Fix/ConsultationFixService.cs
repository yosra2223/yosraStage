using Microsoft.EntityFrameworkCore;
using SmartMed.Domain.Entities.Audit;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Fix
{
    public class ConsultationFixService
    {
        private readonly SmartMedDbContext _db;

        public ConsultationFixService(SmartMedDbContext db)
        {
            _db = db;
        }

        public async Task<List<FixLog>> RunFixAsync()
        {
            var logs = new List<FixLog>();

            //  1. EndDate manquant → StartDate + RestDays
            var closedWithoutEnd = await _db.GeneralConsultations
                .Where(c => c.Closed && c.EndDate == null && c.RestDays > 0)
                .ToListAsync();

            foreach (var c in closedWithoutEnd)
            {
                c.EndDate = c.StartDate.AddDays(c.RestDays);
                logs.Add(new FixLog
                {
                    Type = "EndDateFix",
                    ConsultationId = c.Id,
                    Message = $"EndDate fixé à {c.EndDate:yyyy-MM-dd}",
                    Timestamp = DateTime.UtcNow
                });
            }

            //  2. EndDate incohérent → suppression
            var openWithBadEnd = await _db.GeneralConsultations
                .Where(c => !c.Closed && c.EndDate != null && c.EndDate < c.StartDate)
                .ToListAsync();

            foreach (var c in openWithBadEnd)
            {
                logs.Add(new FixLog
                {
                    Type = "EndDateFix",
                    ConsultationId = c.Id,
                    Message = $"EndDate supprimé (était {c.EndDate:yyyy-MM-dd})",
                    Timestamp = DateTime.UtcNow
                });
                c.EndDate = null;
            }

            //  3. Repos négatif → 0
            var badRest = await _db.GeneralConsultations
                .Where(c => c.RestDays < 0)
                .ToListAsync();

            foreach (var c in badRest)
            {
                logs.Add(new FixLog
                {
                    Type = "RestDaysFix",
                    ConsultationId = c.Id,
                    Message = $"Repos corrigé de {c.RestDays} → 0",
                    Timestamp = DateTime.UtcNow
                });
                c.RestDays = 0;
            }

            await _db.SaveChangesAsync();
            return logs;
        }
        public async Task<List<string>> PreviewFixAsync()
        {
            var preview = new List<string>();

            //  1. EndDate manquant pour consultations clôturées
            var closedWithoutEnd = await _db.GeneralConsultations
                .Where(c => c.Closed && c.EndDate == null && c.RestDays > 0)
                .Select(c => c.Id)
                .ToListAsync();

            if (closedWithoutEnd.Any())
                preview.Add($"EndDate serait ajouté pour {closedWithoutEnd.Count} consultations clôturées : {string.Join(", ", closedWithoutEnd)}");

            //  2. EndDate incohérent pour consultations ouvertes
            var openWithBadEnd = await _db.GeneralConsultations
                .Where(c => !c.Closed && c.EndDate != null && c.EndDate < c.StartDate)
                .Select(c => c.Id)
                .ToListAsync();

            if (openWithBadEnd.Any())
                preview.Add($"EndDate serait supprimé pour {openWithBadEnd.Count} consultations ouvertes incohérentes : {string.Join(", ", openWithBadEnd)}");

            //  3. Repos négatif
            var badRest = await _db.GeneralConsultations
                .Where(c => c.RestDays < 0)
                .Select(c => new { c.Id, c.RestDays })
                .ToListAsync();

            if (badRest.Any())
            {
                var details = badRest.Select(c => $"#{c.Id} ({c.RestDays})");
                preview.Add($"Repos négatif corrigé pour {badRest.Count} consultations : {string.Join(", ", details)}");
            }

            return preview;
        }

    }
}
