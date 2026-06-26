using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartMed.Application.AI.Audit;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Factories;
using SmartMed.Application.AI.Interfaces;
using SmartMed.Application.AI.Responders;
using SmartMed.Application.AI.Runner;
using SmartMed.Application.AI.Services;
using SmartMed.Application.AI.Simulation;
using SmartMed.Application.AI.Validation;
using SmartMed.Application.Common.Interfaces;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using SmartMed.Application.Metier.Allergies.Interfaces;
using SmartMed.Application.Metier.Allergies.Mappers;
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.MedicalInformation.Interfaces;
using SmartMed.Application.Metier.Medicaments.Interfaces;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Ordonnances.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientBilan.Interfaces;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.RendezVous.Interfaces;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Infrastructure;
using SmartMed.Infrastructure.AI;
using SmartMed.Infrastructure.Identity.Services;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Services;
using SmartMed.Infrastructure.Services.Metier;
using SmartMedIA.Infra.Services.Chat;
using SmartMed.Infrastructure.Persistance.Audit;
using SmartMed.Infrastructure.Persistance.Fix;
using SmartMed.Infrastructure.Persistance.Services;
using System.Reflection;
using System.Text;

using static SmartMed.Application.AI.Configuration.SmartMedEngineOptions;

namespace SmartMed.WebApi.Configurations
{
    public static class StartupExtensions
    {
        public static void AddSmartMedAuthentication(this IServiceCollection services, IConfiguration config)
        {
            var jwtSettings = config.GetSection("Jwt");
            var key = jwtSettings["Key"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("La clé JWT est manquante ou vide dans la configuration.");

            if (string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException("L’émetteur JWT est manquant ou vide dans la configuration.");

            if (string.IsNullOrWhiteSpace(audience))
                throw new InvalidOperationException("L’audience JWT est manquante ou vide dans la configuration.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidAudience = audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                    };
                });
        }


        public static void AddSmartMedSwagger(this IServiceCollection services, IConfiguration config)
        {
            services.AddSwaggerGen(options =>
            {
                //  Active la lecture des commentaires XML pour afficher les descriptions dans Swagger UI
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
                //////////////////////////////////////////////////////////////////////
                options.DocInclusionPredicate((groupName, apiDesc) =>
                    apiDesc.GroupName != null && apiDesc.GroupName == groupName);

                options.SwaggerDoc("Authentification", new OpenApiInfo
                {
                    Title = "Module Authentification",
                    Version = "v1",
                    Description = "Endpoints liés à l'identité, login, register, etc."
                });

                options.SwaggerDoc("Cabinet", new OpenApiInfo
                {
                    Title = "Module Cabinet",
                    Version = "v1",
                    Description = "Gestion des cabinets médicaux"
                });

                options.SwaggerDoc("PatientAllergie", new OpenApiInfo
                {
                    Title = "Module Patient Allergie",
                    Version = "v1",
                    Description = "Gestion des allergies des patients"
                });
                options.SwaggerDoc("AllergiesGlobales", new OpenApiInfo 
                { 
                    Title = "Module Allergies Globales", 
                    Version = "v1", 
                    Description = "Gestion des allergies globales" 
                });
                options.SwaggerDoc("PatientBilan", new OpenApiInfo
                {
                    Title = "Module Patient Bilan",
                    Version = "v1",
                    Description = "Gestion des bilans médicaux des patients"
                });


                options.SwaggerDoc("CabinetPlanning", new OpenApiInfo
                {
                    Title = "Module CabinetPlanning",
                    Version = "v1",
                    Description = "Gestion des Cabinets Planning"
                });

                options.SwaggerDoc("message", new OpenApiInfo
                {
                    Title = "Module Messages",
                    Version = "v1",
                    Description = "Gestion des Messages"
                });

                options.SwaggerDoc("Ordonnances", new OpenApiInfo
                {
                    Title = "Module Ordonnances",
                    Version = "v1",
                    Description = "Gestion des Ordonnances"
                });

                options.SwaggerDoc("Patient", new OpenApiInfo
                {
                    Title = "Module Patient",
                    Version = "v1",
                    Description = "Gestion des patients"
                });
                options.SwaggerDoc("ExamenPhysique", new OpenApiInfo
                {
                    Title = "Module ExamenPhysique",
                    Version = "v1",
                    Description = "Gestion des Examens Physiques"
                });
                options.SwaggerDoc("Medicaments", new OpenApiInfo
                {
                    Title = "Module Cabinet Médicaments",
                    Version = "v1",
                    Description = "Gestion des médicaments disponibles dans les cabinets médicaux et dentaires"
                });

                options.SwaggerDoc("Notes", new OpenApiInfo
                {
                    Title = "Module Notes",
                    Version = "v1",
                    Description = "Gestion Notes User"
                });

                options.SwaggerDoc("ConsultationsPatient", new OpenApiInfo
                {
                    Title = "Module Consultations Patient",
                    Version = "v1",
                    Description = "Gestion Consultations Patient"
                });
                options.SwaggerDoc("MedicalInformations", new OpenApiInfo
                {
                    Title = "Module Informations Médicales",
                    Version = "v1",
                    Description = "Gestion des informations médicales des cabinets"
                });


                options.SwaggerDoc("RendezVous", new OpenApiInfo
                {
                    Title = "Module Rendez-Vous",
                    Version = "v1",
                    Description = "Gestion des Rendez-Vous"
                });

                options.SwaggerDoc("IA", new OpenApiInfo
                {
                    Title = "Module Intelligence Artificielle",
                    Version = "v1",
                    Description = "Analyse sémantique, OCR, recommandations, moteur IA local"
                });

                options.SwaggerDoc("Consultation", new OpenApiInfo
                {
                    Title = "Module Consultation",
                    Version = "v1",
                    Description = "Gestion des Consultations"
                });

                options.SwaggerDoc("TypesMedicaments", new OpenApiInfo { Title = "Module Types Médicaments", Version = "v1" });
                options.SwaggerDoc("TraitmentTypes", new OpenApiInfo { Title = "Module Types de Traitement", Version = "v1" });
                options.SwaggerDoc("Referral", new OpenApiInfo { Title = "Module Réorientation Patient", Version = "v1" });
                options.SwaggerDoc("Profile", new OpenApiInfo { Title = "Module Profil", Version = "v1" });
                options.SwaggerDoc("Patientsdentaire", new OpenApiInfo { Title = "Module Patients Dentaires", Version = "v1" });
                options.SwaggerDoc("PatientDocument", new OpenApiInfo { Title = "Module Documents Patients", Version = "v1" });
                options.SwaggerDoc("OrdonnanceMedicament", new OpenApiInfo { Title = "Module Médicaments dans l'Ordonnance", Version = "v1" });
                options.SwaggerDoc("LettreMedecin", new OpenApiInfo { Title = "Module Lettre Médecin", Version = "v1" });
                options.SwaggerDoc("HistoriqueMedical", new OpenApiInfo { Title = "Module Historique Médical", Version = "v1" });
                options.SwaggerDoc("PatientHistoriqueMedical", new OpenApiInfo { Title = "Module Historique Médecin", Version = "v1" });
                options.SwaggerDoc("GeneralUnit", new OpenApiInfo { Title = "Module Unités Générales", Version = "v1" });
                options.SwaggerDoc("Chat", new OpenApiInfo { Title = "Module Chat IA", Version = "v1" });
                options.SwaggerDoc("patientcertificats", new OpenApiInfo { Title = "Module Certificats Patients", Version = "v1" });


                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Entrez 'Bearer {votre_token}' pour accéder aux endpoints sécurisés."
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });

                // Permet l'export YAML
                options.SupportNonNullableReferenceTypes();


            });

        }
        public static void AddSmartMedServices(this IServiceCollection services, IConfiguration config)
        {
            //  Configuration des options
            services.Configure<SmartMedEngineOptions>(config.GetSection("SmartMedEngineOptions"));
            services.Configure<OllamaOptions>(config.GetSection("SmartMedEngineOptions:Ollama"));
            services.Configure<GeminiOptions>(config.GetSection("SmartMedEngineOptions:Gemini"));

            //  Résolution pour SymptomSeeder
            services.AddScoped<IStructuredResponder, StructuredResponder>();
            services.AddScoped<IIntelligentResponder>(sp =>
                sp.GetRequiredService<IStructuredResponder>());

            services.AddScoped<IIntelligentResponder, SmartMedEngineService>();

            //  Infrastructure : moteurs IA et sélecteurs
            services.AddSmartMedInfrastructure();

            //  HttpClient uniquement, pas de double enregistrement
            services.AddHttpClient<OllamaResponder>();
            services.AddHttpClient<GeminiClient>();

            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IFallbackService, FallbackService>();
            services.AddScoped<ILatencyMonitorService, LatencyMonitorService>();
            services.AddScoped<IPromptOptimizer, PromptOptimizer>();

            services.AddScoped<PromptAuditService>(provider =>
            {
                var options = provider.GetRequiredService<IOptions<SmartMedEngineOptions>>();
                var logger = provider.GetRequiredService<ILogger<PromptAuditService>>();
                var promptPath = options.Value?.Paths?.Prompts;

                if (string.IsNullOrWhiteSpace(promptPath))
                    throw new InvalidOperationException("SmartMedEngineOptions:Paths:Prompts est manquant ou vide.");

                var auditPath = Path.Combine(promptPath, "audit");
                Directory.CreateDirectory(auditPath);

                return new PromptAuditService(auditPath, logger);
            });

            //  Moteur IA principal
            services.AddScoped<SmartMedEngineService>(sp =>
            {
                var engineOptions = sp.GetRequiredService<IOptions<SmartMedEngineOptions>>();
                var ollamaOptions = sp.GetRequiredService<IOptions<OllamaOptions>>();
                var geminiOptions = sp.GetRequiredService<IOptions<GeminiOptions>>();
                var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
                var latencyMonitor = sp.GetRequiredService<ILatencyMonitorService>();
                var fallback = sp.GetRequiredService<IFallbackService>();
                var optimizer = sp.GetRequiredService<IPromptOptimizer>();
                var audit = sp.GetRequiredService<PromptAuditService>();
                var dbFactory = sp.GetRequiredService<IDbContextFactory<SmartMedIA_IntelligenceContext>>();
                var responder = sp.GetRequiredService<IStructuredResponder>();

                return new SmartMedEngineService(
                    engineOptions,
                    ollamaOptions,
                    geminiOptions,
                    loggerFactory,
                    latencyMonitor,
                    fallback,
                    optimizer,
                    audit,
                    dbFactory,
                    responder,
                    sp
                );
            });

            // Simulation et validation
            services.AddScoped<MedicalCaseSimulatorService>();
            services.AddScoped<SmartMedEngineFactory>();
            services.AddSingleton<SmartMedEngineValidator>();
            services.AddScoped<ConsultationAuditService>();
            services.AddScoped<ConsultationFixService>();

            //  Service métier
            services.AddScoped<IGeneralPatientService, GeneralPatientService>();
            services.AddScoped<ICabinetService, GeneralCabinetService>();
            services.AddScoped<IRendezVousService, GeneralRendezVousService>();
            services.AddScoped<IConsultationService, GeneralConsultationService>();
            services.AddScoped<ICabinetPlanningService, CabinetPlanningService>();
            services.AddScoped<INoteService, GeneralNoteService>();
            services.AddScoped<IExamenPhysiqueService, GeneralExamenPhysiqueService>();
            services.AddScoped<IPatientConsultationService, PatientConsultationService>();
            services.AddScoped<IOrdonnanceService, OrdonnanceService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IPatientAllergieRepository, PatientAllergieService>();
            services.AddScoped<IPatientBilanService, PatientBilanService>();
            services.AddScoped<IGeneralAllergyService, GeneralAllergyService>();
            services.AddAutoMapper(typeof(GeneralAllergyProfile).Assembly);
            services.AddScoped<IGeneralMedicamentService, GeneralMedicamentService>(); 
            services.AddAutoMapper(typeof(GeneralAllergyProfile).Assembly);
            services.AddScoped<IMedicalInformationService, MedicalInformationService>();
            
            // New services
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<ITraitmentTypeService, TraitmentTypeService>();
            services.AddScoped<ITypeMedicamentService, TypeMedicamentService>();
            services.AddScoped<IReferralService, ReferralService>();
            services.AddScoped<IUnitService, UnitService>();
            services.AddScoped<IHistoriqueMedicalService, HistoriqueMedicalService>();
            services.AddScoped<ILettreMedecinService, LettreMedecinService>();
            services.AddScoped<IOrdonnanceMedicamentService, OrdonnanceMedicamentService>();
            services.AddScoped<IPatientCertificatService, PatientCertificatService>();
            services.AddScoped<IPatientDentaireService, PatientDentaireService>();
            services.AddScoped<IHistoriqueService, HistoriqueService>();
            services.AddScoped<IPatientDocument, PatientDocumentService>();
        }
        public static async Task RunSmartMedStartupTasksAsync(this IServiceProvider services, ILogger logger)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            try
            {
                //  Validation configuration IA
                var validator = provider.GetRequiredService<SmartMedEngineValidator>();
                validator.Validate();

                //  Vérification base IA
                var db = provider.GetRequiredService<SmartMedIA_IntelligenceContext>();
                var count = await db.IA_Prompts.CountAsync();
                logger.LogInformation("Base IA connectée, prompts existants : {Count}", count);

             
                //  Instanciation du moteur IA via factory
                var factory = provider.GetRequiredService<SmartMedEngineFactory>();
                var engine = factory.Create();

                //  Simulation d’un cas médical
                var testCase = new IAMedicalCase
                {
                    Nom = "Test",
                    Symptomes = "fatigue, fièvre",
                    Diagnostic = "",
                    Recommandation = "",
                    Valide = false,
                };

                var response = await engine.DiagnostiquerAsync(testCase);
                logger.LogInformation(" Moteur IA opérationnel. Réponse : {Response}", response);

                //  Versionnage du test via simulateur
                var simulator = provider.GetRequiredService<MedicalCaseSimulatorService>();
                var simulation = await simulator.SimulateAsync(testCase, versionTag: "startup-check");
                logger.LogInformation("Simulation enregistrée. Score : {Score}, Version : {Version}", simulation.Score, simulation.VersionTag);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors de l'initialisation du moteur IA.");
            }
        }
        public static void UseSmartMedSwaggerUI(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/CabinetPlanning/swagger.json", "Module Cabinet Planning");
                c.SwaggerEndpoint("/swagger/ConsultationsPatient/swagger.json", "Module Consultations Patient");
                c.SwaggerEndpoint("/swagger/Notes/swagger.json", "Module Notes User");
                c.SwaggerEndpoint("/swagger/ExamenPhysique/swagger.json", "Module Examen Physique Patients");
                c.SwaggerEndpoint("/swagger/Authentification/swagger.json", "Module Authentification");
                c.SwaggerEndpoint("/swagger/Cabinet/swagger.json", "Module Cabinet");
                c.SwaggerEndpoint("/swagger/Patient/swagger.json", "Module Patient");
                c.SwaggerEndpoint("/swagger/RendezVous/swagger.json", "Module Rendez-vous");
                c.SwaggerEndpoint("/swagger/IA/swagger.json", "Module Intelligence Artificielle");
                c.SwaggerEndpoint("/swagger/Consultation/swagger.json", "Module Consultation");
                c.SwaggerEndpoint("/swagger/message/swagger.json", "Module Messages");
                c.SwaggerEndpoint("/swagger/Ordonnances/swagger.json", "Module Ordonnances");
                c.SwaggerEndpoint("/swagger/PatientAllergie/swagger.json", "Module Patient Allergie");
                c.SwaggerEndpoint("/swagger/PatientBilan/swagger.json", "Module Patient Bilan");
                c.SwaggerEndpoint("/swagger/AllergiesGlobales/swagger.json", "Module Allergies Globales");
                c.SwaggerEndpoint("/swagger/Medicaments/swagger.json", "Module Cabinet Médicaments");
                c.SwaggerEndpoint("/swagger/MedicalInformations/swagger.json", "Module Informations Médicales");
                
                c.SwaggerEndpoint("/swagger/TypesMedicaments/swagger.json", "Module Types Médicaments");
                c.SwaggerEndpoint("/swagger/TraitmentTypes/swagger.json", "Module Types de Traitement");
                c.SwaggerEndpoint("/swagger/Referral/swagger.json", "Module Réorientation Patient");
                c.SwaggerEndpoint("/swagger/Profile/swagger.json", "Module Profil");
                c.SwaggerEndpoint("/swagger/Patientsdentaire/swagger.json", "Module Patients Dentaires");
                c.SwaggerEndpoint("/swagger/PatientDocument/swagger.json", "Module Documents Patients");
                c.SwaggerEndpoint("/swagger/OrdonnanceMedicament/swagger.json", "Module Médicaments Ordonnance");
                c.SwaggerEndpoint("/swagger/LettreMedecin/swagger.json", "Module Lettre Médecin");
                c.SwaggerEndpoint("/swagger/HistoriqueMedical/swagger.json", "Module Historique Médical");
                c.SwaggerEndpoint("/swagger/PatientHistoriqueMedical/swagger.json", "Module Historique Médecin");
                c.SwaggerEndpoint("/swagger/GeneralUnit/swagger.json", "Module Unités Générales");
                c.SwaggerEndpoint("/swagger/Chat/swagger.json", "Module Chat IA");
                c.SwaggerEndpoint("/swagger/patientcertificats/swagger.json", "Module Certificats Patients");
                c.RoutePrefix = string.Empty;
            });
        }
    }
}
