using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using SmartMed.Domain.Entities;

namespace SmartMed.Application.AI.Simulation
{
    public class MedicalCaseSimulatorService
    {
        private readonly SmartMedIA_IntelligenceContext _db;

        public MedicalCaseSimulatorService(SmartMedIA_IntelligenceContext db)
        {
            _db = db;
        }

        public async Task<IASimulationRun> SimulateAsync(IAMedicalCase cas, string versionTag = "v1")
        {
            var model = await _db.IA_Models.FirstOrDefaultAsync(m => m.Name == versionTag);

            if (model == null)
                throw new InvalidOperationException($"Modèle introuvable : {cas.Nom}");

            var prompt = $"Simulation IA pour le cas {cas.Nom}";

            var simulation = IASimulationRun.Create(
                caseId: cas.Id,
                modelId: model.ModelId,
                prompt: prompt,
                response: "",
                score: 0f,
                passed: false,
                versionTag: versionTag,
                engine: model.Name
            );

            _db.IA_SimulationRuns.Add(simulation);
            await _db.SaveChangesAsync();
            return simulation;
        }
    }
}
