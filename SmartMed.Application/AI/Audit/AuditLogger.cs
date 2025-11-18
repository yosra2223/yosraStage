using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Interfaces.SmartMed.Application.AI.Audit;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using System.Text.Json;

namespace SmartMed.Application.AI.Audit
{
    public class AuditLogger : IAuditLogger
    {
        private readonly SmartMedIA_IntelligenceContext _db;
        private readonly Random _random = new();

        public AuditLogger(SmartMedIA_IntelligenceContext db)
        {
            _db = db;
        }

        public async Task LogAsync(string table, string type, string key, object data, string engine = "Unknown")
        {
            _db.IA_AuditLogs.Add(new IAAuditLog
            {
                AuditId = _random.Next(100000, 999999),
                TableName = table,
                Type = type,
                DateTime = DateTime.UtcNow,
                PrimaryKey = key,
                NewValues = JsonSerializer.Serialize(data),
                Engine = engine 
            });

            await _db.SaveChangesAsync();
        }
    }
}
