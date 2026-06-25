using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Configuration.Models.Intelligence;

namespace SmartMed.Application.Configuration.Database
{
    public class SmartMedIA_IntelligenceContext : DbContext
    {
        public SmartMedIA_IntelligenceContext(DbContextOptions<SmartMedIA_IntelligenceContext> options)
            : base(options)
        {
        }

        // Déclaration des tables IA
        public DbSet<IAModel> IA_Models { get; set; }
        public DbSet<IAModelOptions> IA_ModelOptions { get; set; }
        public DbSet<IAMedicalCase> IA_MedicalCases { get; set; }

        public DbSet<IASession> IA_Sessions { get; set; }
        public DbSet<IAPrompt> IA_Prompts { get; set; }
        public DbSet<IAResponse> IA_Responses { get; set; }
        public DbSet<IAAuditLog> IA_AuditLogs { get; set; }
        public DbSet<IATokenUsage> IA_TokenUsage { get; set; }
        public DbSet<IABenchmark> IA_Benchmarks { get; set; }
        public DbSet<IALearningEvent> IA_LearningEvents { get; set; }
        public DbSet<IACorrection> IA_Corrections { get; set; }
        public DbSet<IASimulationCase> IA_SimulationCases { get; set; }
        public DbSet<IASimulationRun> IA_SimulationRuns { get; set; }
        public DbSet<IAStorageRegistry> IA_StorageRegistry { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //  Forcer les noms de table pour éviter les erreurs EF
            modelBuilder.Entity<IAAuditLog>().ToTable("IA_AuditLogs");
            modelBuilder.Entity<IAModel>().ToTable("IA_Models");
            modelBuilder.Entity<IAModelOptions>().ToTable("IA_ModelOptions");
            modelBuilder.Entity<IAMedicalCase>().ToTable("IA_MedicalCases");
            modelBuilder.Entity<IASession>().ToTable("IA_Sessions");
            modelBuilder.Entity<IAPrompt>().ToTable("IA_Prompts");
            modelBuilder.Entity<IAResponse>().ToTable("IA_Responses");
            modelBuilder.Entity<IATokenUsage>().ToTable("IA_TokenUsage");
            modelBuilder.Entity<IABenchmark>().ToTable("IA_Benchmarks");
            modelBuilder.Entity<IALearningEvent>().ToTable("IA_LearningEvents");
            modelBuilder.Entity<IACorrection>().ToTable("IA_Corrections");
            modelBuilder.Entity<IASimulationCase>().ToTable("IA_SimulationCases");
            modelBuilder.Entity<IASimulationRun>().ToTable("IA_SimulationRuns");
            modelBuilder.Entity<IAStorageRegistry>().ToTable("IA_StorageRegistry");

            //  Clés primaires explicites
            modelBuilder.Entity<IAModel>().HasKey(m => m.ModelId);
            modelBuilder.Entity<IAModelOptions>().HasKey(m => m.Id);
            modelBuilder.Entity<IAMedicalCase>().HasKey(c => c.Id);
            modelBuilder.Entity<IASession>().HasKey(s => s.SessionId);
            modelBuilder.Entity<IAPrompt>().HasKey(p => p.PromptId);
            modelBuilder.Entity<IAResponse>().HasKey(r => r.ResponseId);
            modelBuilder.Entity<IAAuditLog>().HasKey(a => a.AuditId);
            modelBuilder.Entity<IATokenUsage>().HasKey(t => t.UsageId);
            modelBuilder.Entity<IABenchmark>().HasKey(b => b.Id);
            modelBuilder.Entity<IALearningEvent>().HasKey(l => l.LearningId);
            modelBuilder.Entity<IACorrection>().HasKey(c => c.CorrectionId);
            modelBuilder.Entity<IASimulationCase>().HasKey(s => s.CaseId);
            modelBuilder.Entity<IASimulationRun>().HasKey(r => r.RunId);
            modelBuilder.Entity<IAStorageRegistry>().HasKey(s => s.StorageId);

            //  Colonne calculée SQL
            modelBuilder.Entity<IATokenUsage>()
                .Property(t => t.TotalTokens)
                .HasComputedColumnSql("[PromptTokens] + [ResponseTokens]", stored: true);

            //  Indexs recommandés pour performance
            modelBuilder.Entity<IASimulationRun>()
                .HasIndex(r => new { r.ModelId, r.CaseId });

            modelBuilder.Entity<IAPrompt>()
                .HasIndex(p => new { p.ModelId, p.SessionId });

            modelBuilder.Entity<IAResponse>()
                .HasIndex(r => r.PromptId);

            modelBuilder.Entity<IAMedicalCase>()
                .HasIndex(c => c.Nom);
        }
    }
}
