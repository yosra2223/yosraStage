using Microsoft.EntityFrameworkCore;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Audit
{
    public class ConsultationAuditService
    {
        private readonly SmartMedDbContext _db;

        public ConsultationAuditService(SmartMedDbContext db)
        {
            _db = db;
        }
        public async Task<List<string>> RunAuditAsync()
        {
            var alerts = new List<string>();

            //  Doublons patient/date/médecin (évaluation côté client)
            var allConsultations = await _db.GeneralConsultations
                .Select(c => new { c.IdPatient, c.Doctor, c.StartDate })
                .ToListAsync();

            var doublons = allConsultations
                .GroupBy(c => new { c.IdPatient, c.Doctor, c.StartDate })
                .Where(g => g.Count() > 1)
                .ToList();

            if (doublons.Any())
                alerts.Add($"🔍 Doublons détectés : {doublons.Count} groupes.");

            //  Clôturées sans EndDate
            var closedWithoutEnd = await _db.GeneralConsultations
                .Where(c => c.Closed && c.EndDate == null)
                .CountAsync();

            if (closedWithoutEnd > 0)
                alerts.Add($"⚠️ Consultations clôturées sans EndDate : {closedWithoutEnd}");

            // Ouvertes avec EndDate incohérente
            var openWithBadEnd = await _db.GeneralConsultations
                .Where(c => !c.Closed && c.EndDate != null && c.EndDate < c.StartDate)
                .CountAsync();

            if (openWithBadEnd > 0)
                alerts.Add($"⚠️ Consultations ouvertes avec EndDate incohérente : {openWithBadEnd}");

            //  Repos incohérent
            var badRest = await _db.GeneralConsultations
                .Where(c => c.RestDays < 0 || c.Closed && c.RestDays == 0)
                .CountAsync();

            if (badRest > 0)
                alerts.Add($"🧪 Repos incohérent : {badRest}");

            return alerts;
        }

    }
}
