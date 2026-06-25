using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Exceptions;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;


namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Services
{
    public class HistoriqueService : IHistoriqueService
    {
        private readonly SmartMedDbContext _context;

        public HistoriqueService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateHistoriqueAsync(CreateHistoriqueCommand command)
        {
            var entity = new GeneralPatientHistoriqueMedecin
            {
                IdPatient = command.IdPatient,
                IdMedecin = command.IdMedecin,
                DateDebut = command.DateDebut,
                DateFin = command.DateFin
            };

            _context.GeneralPatientHistoriqueMedecins.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task<HistoriqueDto> GetHistoriqueByIdAsync(int id)
        {
            var entity = await _context.GeneralPatientHistoriqueMedecins
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new HistoriqueNotFoundException(id);

            return MapToDto(entity);
        }

        public async Task<IEnumerable<HistoriqueDto>> GetHistoriquesByPatientAsync(int idPatient)
        {
            var list = await _context.GeneralPatientHistoriqueMedecins
                .Where(x => x.IdPatient == idPatient)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<HistoriqueDto>> GetHistoriquesByMedecinAsync(int idMedecin)
        {
            var list = await _context.GeneralPatientHistoriqueMedecins
                .Where(x => x.IdMedecin == idMedecin)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task UpdateHistoriqueAsync(UpdateHistoriqueCommand command)
        {
            var entity = await _context.GeneralPatientHistoriqueMedecins
                .FirstOrDefaultAsync(x => x.Id == command.Id);

            if (entity == null)
                throw new HistoriqueNotFoundException(command.Id);

            entity.DateDebut = command.DateDebut;
            entity.DateFin = command.DateFin;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteHistoriqueAsync(int id)
        {
            var entity = await _context.GeneralPatientHistoriqueMedecins
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new HistoriqueNotFoundException(id);

            _context.GeneralPatientHistoriqueMedecins.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private static HistoriqueDto MapToDto(GeneralPatientHistoriqueMedecin e)
        {
            return new HistoriqueDto
            {
                Id = e.Id,
                IdPatient = e.IdPatient,
                IdMedecin = e.IdMedecin,
                NomPatient = e.NomPatient,
                NomMedecin = e.NomMedecin,
                DateDebut = e.DateDebut.GetValueOrDefault(),
                DateFin = e.DateFin
            };
        }
    }
}
