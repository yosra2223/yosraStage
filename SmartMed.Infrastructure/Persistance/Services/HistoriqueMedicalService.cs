using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.DTOs;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using static SmartMed.Application.Metier.HistoriqueMedical.Exceptions.HistoriqueException;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class HistoriqueMedicalService : IHistoriqueMedicalService 
    {
        private readonly SmartMedDbContext _context;

        public HistoriqueMedicalService(SmartMedDbContext context)
        {
            _context = context;
        }

     
        public async Task<int> CreateAsync(CreateHistoriqueCommand request)
        {
            var historiqueMedical = new GeneralPatientHistoriqueMedical
            {
                IdPatient = request.IdPatient,
                IdConsultation = request.IdConsultation,
                IdMedecin = request.IdMedecin,
                AntecedentsMedicaux = request.AntecedentsMedicaux,
                AntecedentsChirurgicaux = request.AntecedentsChirurgicaux,
                TraitementsChroniques = request.TraitementsChroniques,
                AllergiesConnues = request.AllergiesConnues,
                HabitudesDeVie = request.HabitudesDeVie,
                ContexteFamilial = request.ContexteFamilial,
                ContexteSocial = request.ContexteSocial,
                TagsHistorique = request.TagsHistorique,
                ScoreComplexite = request.ScoreComplexite,
                CommentaireMedecin = request.CommentaireMedecin,
            };

            _context.GeneralPatientHistoriqueMedicals.Add(historiqueMedical);
            await _context.SaveChangesAsync();

            return historiqueMedical.Id;
        }
       public async Task<int> UpdateAsync(UpdateHistoriqueCommand command)
        {
            var historique = await _context.GeneralPatientHistoriqueMedicals
                .FirstOrDefaultAsync(h => h.Id == command.Id);

            if (historique == null)
                throw new HistoriqueMedicalNotFoundException(
                    $"Historique {command.Id} introuvable");

            historique.IdPatient = command.Dto.IdPatient;
            historique.IdConsultation = command.Dto.IdConsultation;
            historique.IdMedecin = command.Dto.IdMedecin;

            historique.AntecedentsMedicaux = command.Dto.AntecedentsMedicaux;
            historique.AntecedentsChirurgicaux = command.Dto.AntecedentsChirurgicaux;
            historique.TraitementsChroniques = command.Dto.TraitementsChroniques;
            historique.AllergiesConnues = command.Dto.AllergiesConnues;
            historique.HabitudesDeVie = command.Dto.HabitudesDeVie;
            historique.ContexteFamilial = command.Dto.ContexteFamilial;
            historique.ContexteSocial = command.Dto.ContexteSocial;
            historique.TagsHistorique = command.Dto.TagsHistorique;
            historique.ScoreComplexite = command.Dto.ScoreComplexite;
            historique.CommentaireMedecin = command.Dto.CommentaireMedecin;

            await _context.SaveChangesAsync();
            return historique.Id;
        }



        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GeneralPatientHistoriqueMedicals
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new KeyNotFoundException("Historique médical introuvable");

            _context.GeneralPatientHistoriqueMedicals.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<GeneralPatientHistoriqueMedical?> GetByIdAsync(int id)
        {
            return await _context.GeneralPatientHistoriqueMedicals
                .Include(x => x.IdPatientNavigation)
                .Include(x => x.IdConsultationNavigation)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<GeneralPatientHistoriqueMedical>> GetByPatientAsync(int patientId)
        {
            return await _context.GeneralPatientHistoriqueMedicals
                .Where(x => x.IdPatient == patientId)
                .OrderByDescending(x => x.DateSaisie)
                .ToListAsync();
        }

        public async Task<List<GeneralPatientHistoriqueMedical>> GetByConsultationAsync(int consultationId)
        {
            return await _context.GeneralPatientHistoriqueMedicals
                .Where(x => x.IdConsultation == consultationId)
                .ToListAsync();
        }
    
    // 🔐 Vérifier patient
        public async Task<bool> PatientExistsAsync(int patientId)
        {
            return await _context.GeneralPatients
                .AnyAsync(p => p.Id == patientId);
        }

        // 🔐 Vérifier consultation
        public async Task<bool> ConsultationExistsAsync(int consultationId)
        {
            return await _context.GeneralPatientConsultations
                .AnyAsync(c => c.Id == consultationId);
        }

        // 🔐 Vérifier médecin
        public async Task<bool> MedecinExistsAsync(int medecinId)
        {
            return await _context.GeneralPatientHistoriqueMedicals
                .AnyAsync(m => m.Id == medecinId);
        }

    }
}
