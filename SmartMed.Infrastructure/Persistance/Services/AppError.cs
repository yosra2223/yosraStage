using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class AppErrorLogger
    {
        private readonly SmartMedDbContext _context;

        public AppErrorLogger(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(AppError error)
        {
            _context.AppErrors.Add(error);
            await _context.SaveChangesAsync();
        }
    }
}
