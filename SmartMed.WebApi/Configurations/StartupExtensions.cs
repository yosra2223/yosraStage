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
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Application.Metier.HistoriqueMedical.Interface;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using SmartMed.Application.Metier.Ordonnances.Interfaces;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Services;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Application.Metier.RendezVous.Interfaces;
using SmartMed.Infrastructure;
using SmartMed.Infrastructure.AI;
using SmartMed.Infrastructure.Identity.Services;
using SmartMed.Infrastructure.Persistance.Audit;
using SmartMed.Infrastructure.Persistance.Fix;
using SmartMed.Infrastructure.Persistance.Services;
using SmartMed.Infrastructure.Services.Metier;
using SmartMedIA.Infra.Services.Chat;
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

                options.SwaggerDoc("Chat", new OpenApiInfo
                {
                    Title = "Module Chat Temps Réel",
                    Version = "v1",
                    Description = "Gestion Chat Temps Réel"
                });

                options.SwaggerDoc("OrdonnanceMedicament", new OpenApiInfo
                {
                    Title = "Module Ordonnance Medicaments",
                    Version = "v1",
                    Description = "Gestion des Medicament dans un Ordonnance"
                });

                options.SwaggerDoc("Cabinet", new OpenApiInfo
                {
                    Title = "Module Cabinet",
                    Version = "v1",
                    Description = "Gestion des cabinets médicaux"
                });

                options.SwaggerDoc("CabinetPlanning", new OpenApiInfo
                {
                    Title = "Module CabinetPlanning",
                    Version = "v1",
                    Description = "Gestion des Cabinets Planning"
                });

                options.SwaggerDoc("patientcertificats", new OpenApiInfo
                {
                    Title = "Module patient certificats",
                    Version = "v1",
                    Description = "Gestion des certificats"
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

                options.SwaggerDoc("Patientsdentaire", new OpenApiInfo
                {
                    Title = "Module Patients dentaire",
                    Version = "v1",
                    Description = "Gestion des Patients dentaire"
                });

                options.SwaggerDoc("LettreMedecin", new OpenApiInfo
                {
                    Title = "Module Lettres Médicales",
                    Version = "v1",
                    Description = "Gestion des lettres médicales"
                });

                options.SwaggerDoc("GeneralUnit", new OpenApiInfo
                {
                    Title = "Module Config Cabinet Unités",
                    Version = "v1",
                    Description = "Gestion des unités de mesure par cabinet"
                });

                options.SwaggerDoc("TypesMedicaments", new OpenApiInfo
                {
                    Title = "Module Configuration Types Médicaments",
                    Version = "v1",
                    Description = "Gestion des types de médicaments par cabinet (classification, multi-cabinets)"
                });

                options.SwaggerDoc("TraitmentTypes", new OpenApiInfo
                {
                    Title = "Module Configuration Types de Traitements",
                    Version = "v1",
                    Description = "Gestion des services et actes médicaux par cabinet (consultations, actes dentaires, tarification, multi-cabinets)"
                });

                options.SwaggerDoc("HistoriqueMedical", new OpenApiInfo
                {
                    Title = "SmartMed - Historique Médical API",
                    Version = "v1"
                });

                options.SwaggerDoc("PatientDocument", new OpenApiInfo
                {
                    Title = "Patient Documents",
                    Version = "v1",
                    Description = "Gestion des documents médicaux des patients"
                });

                options.SwaggerDoc("PatientHistoriqueMedical", new OpenApiInfo
                {
                    Title = "API Patient Historique Médicale",
                    Version = "v1",
                    Description = "Gestion de l'historique médical des patients"
                });

                options.SwaggerDoc("Referral", new OpenApiInfo
                {
                    Title = "Module Références Médicales",
                    Version = "v1",
                    Description = "Gestion des referrals patients / médecins"
                });

                options.SwaggerDoc("Profile", new OpenApiInfo
                {
                    Title = "Module Profil Utilisateur",
                    Version = "v1",
                    Description = "Gestion du profil médecin (infos, spécialité, photo)"
                });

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
            services.AddScoped<IOrdonnanceMedicamentService, OrdonnanceMedicamentService>();
            services.AddScoped<IPatientCertificatService, PatientCertificatService>();
            services.AddScoped<IPatientDentaireService, PatientDentaireService>();
            // Services intégrés depuis medsmartamiraAPI
            services.AddScoped<ILettreMedecinService, LettreMedecinService>();
            services.AddScoped<IUnitService, UnitService>();
            services.AddScoped<ITypeMedicamentService, TypeMedicamentService>();
            services.AddScoped<ITraitmentTypeService, TraitmentTypeService>();
            services.AddScoped<IReferralService, ReferralService>();
            services.AddScoped<IHistoriqueMedicalService, HistoriqueMedicalService>();
            services.AddScoped<IHistoriqueService, HistoriqueService>();
            services.AddScoped<IPatientDocument, PatientDocumentService>();
            // Service Chat
            services.AddScoped<IChatService, ChatService>();          // service métier Chat
            services.AddScoped<NotificationService>();                // service de notifications
            services.AddSignalR();                                    // injection pour ChatHub (SignalR)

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
                c.SwaggerEndpoint("/swagger/OrdonnanceMedicament/swagger.json", "Module Medicaments Ordonnance");
                c.SwaggerEndpoint("/swagger/Chat/swagger.json", "Module Chat Temps Réel");
                c.SwaggerEndpoint("/swagger/patientcertificats/swagger.json", "Module patients Certificats");
                c.SwaggerEndpoint("/swagger/Patientsdentaire/swagger.json", "Module Patients dentaire");
                // Endpoints intégrés depuis medsmartamiraAPI
                c.SwaggerEndpoint("/swagger/LettreMedecin/swagger.json", "Module Lettres Médicales");
                c.SwaggerEndpoint("/swagger/GeneralUnit/swagger.json", "Module Config Cabinet Unités");
                c.SwaggerEndpoint("/swagger/TypesMedicaments/swagger.json", "Module Configuration Types Médicaments");
                c.SwaggerEndpoint("/swagger/TraitmentTypes/swagger.json", "Module Configuration Types de Traitements");
                c.SwaggerEndpoint("/swagger/HistoriqueMedical/swagger.json", "Historique Médical");
                c.SwaggerEndpoint("/swagger/PatientDocument/swagger.json", "Patient Documents");
                c.SwaggerEndpoint("/swagger/PatientHistoriqueMedical/swagger.json", "Patient Historique Médicale");
                c.SwaggerEndpoint("/swagger/Referral/swagger.json", "Module Referral");
                c.SwaggerEndpoint("/swagger/Profile/swagger.json", "Module Profil Utilisateur");

                c.RoutePrefix = string.Empty;
            });
        }
    }
}
