using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartMed.Application.AI.Configuration;
using SmartMed.Application.AI.Services;
using SmartMed.Application.Authentication.Login;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Common.Behaviors;
using SmartMed.Application.Configuration.Database;
using SmartMed.Application.Configuration.Models.Intelligence;
using SmartMed.Application.Metier.CabinetPlanning.Validators;
using SmartMed.Application.Metier.Cabinets.Validators;
using SmartMed.Application.Metier.Chat.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Validators;
using SmartMed.Application.Metier.Consultations.Validators;
using SmartMed.Application.Metier.ExamenPhysique.Validators;
using SmartMed.Application.Metier.GeneralUnit.Validators;
using SmartMed.Application.Metier.LettreMedecin.Validators;
using SmartMed.Application.Metier.Note.Validators;
using SmartMed.Application.Metier.PatientCertificat.Commands;
using SmartMed.Application.Metier.PatientDentaire.Commands;
using SmartMed.Application.Metier.Patients.Queries;
using SmartMed.Application.Metier.Patients.Validators;
using SmartMed.Application.Metier.RendezVous.Validators;
using SmartMed.Domain.Entities.DataIdentity.Role;
using SmartMed.Domain.Entities.DataIdentity.Users;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.ContextChat;
using SmartMed.Infrastructure.Identity.Contexts;
using SmartMed.Infrastructure.Persistance.Services;
using SmartMed.WebApi.Configurations;
using SmartMed.WebApi.Middleware;
using SmartMedIA.Infra.Services.Chat;


var builder = WebApplication.CreateBuilder(args);

// Logging console + niveau debug
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

//  Configuration EF Core pour la base Identity
builder.Services.AddDbContext<IdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MedicalDb")));

builder.Services.AddDbContext<ChatDBContext>(
        options => options.UseSqlServer(builder.Configuration.GetConnectionString("ChatDb")));

// Configuration EF Core pour la base métier principale
builder.Services.AddDbContext<SmartMedDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MedicalDb"));

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging(); // A desactiver En Prod
        options.LogTo(Console.WriteLine, LogLevel.Information);
    }
});

//  Authentification Identity
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<IdentityContext>()
    .AddDefaultTokenProviders();

// Configuration EF Core pour la base IA
builder.Services.AddDbContextFactory<SmartMedIA_IntelligenceContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("IntelligenceDb"));

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.LogTo(Console.WriteLine, LogLevel.Information);
    }
});


//  Authentification JWT via extension
builder.Services.AddSmartMedAuthentication(builder.Configuration);

//  Swagger structuré par module via extension
builder.Services.AddSmartMedSwagger(builder.Configuration);

//  Services IA + métier via extension
builder.Services.AddSmartMedServices(builder.Configuration);

// MediatR + FluentValidation
//builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(RegisterCommand).Assembly,
    typeof(SearchPatientsQuery).Assembly,
        typeof(SendMessageCommand).Assembly
));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateCertificatCommand).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateDentaireCommand).Assembly));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCabinetCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<GeneralPatientValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidatorsFromAssemblyContaining<CreateRendezVousCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateConsultationCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateConsultationCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateNoteValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateNoteValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<DeleteNoteValidator>();

//  Validators du module ExamenPhysique
builder.Services.AddValidatorsFromAssemblyContaining<CreateExamenPhysiqueValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateExamenPhysiqueValidator>();
//  Validators du module LettreMedecin 
builder.Services.AddValidatorsFromAssemblyContaining<CreateLettreMedecinValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateLettreMedecinValidator>();
// Validators du module GeneralUnit
builder.Services.AddValidatorsFromAssemblyContaining<CreateUnitValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateUnitValidator>();
// Validators du module ConfigCabinetTypesMedicaments
builder.Services.AddValidatorsFromAssemblyContaining<CreateTypeMedicamentCommandValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateTypeMedicamentCommandValidator>();
builder.Services.AddScoped<AppErrorLogger>();

// Contrôleurs + AutoMapper
builder.Services.AddControllers()
 .AddJsonOptions(options =>
  {
      options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
      options.JsonSerializerOptions.WriteIndented = true;
  });
builder.Services.AddAutoMapper(typeof(LoginCommandHandler).Assembly);

// Binder des options IA
builder.Services.Configure<SmartMedEngineOptions>(
    builder.Configuration.GetSection("SmartMedEngineOptions"));
// Pour Le chat autorise toutes les origines
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true); // autorise toutes les origines
    });
});

var app = builder.Build();

await app.Services.RunSmartMedStartupTasksAsync(app.Logger);

// Vérification du moteur IA au démarrage
using (var scope = app.Services.CreateScope())
{
    try
    {
        var engine = scope.ServiceProvider.GetRequiredService<SmartMedEngineService>();
        var testCase = new IAMedicalCase
        {
            Nom = "Test",
            Symptomes = "fatigue, fièvre",
            Diagnostic = "",
            Recommandation = "",
            Valide = false
        };

        var response = await engine.DiagnostiquerAsync(testCase);
        Console.WriteLine(" Moteur IA opérationnel. Réponse : " + response);
    }
    catch (Exception ex)
    {
        Console.WriteLine(" Erreur moteur IA au démarrage : " + ex.Message);
    }
}

// Test de connectivité base IA
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<SmartMedIA_IntelligenceContext>();
        var count = await db.IA_Prompts.CountAsync();
        Console.WriteLine($" Base IA connectée, prompts existants : {count}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(" Erreur base IA : " + ex.Message);
    }
}


// Initialisation des données (utilisateurs, rôles, etc.)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var options = scope.ServiceProvider.GetRequiredService<IOptions<SmartMedEngineOptions>>().Value;
        if (string.IsNullOrWhiteSpace(options.Model?.Name))
        {
            Console.WriteLine(" Modèle IA non défini dans la configuration.");
        }
        else
        {
            Console.WriteLine($" Modèle IA configuré : {options.Model.Name}");

            var engine = scope.ServiceProvider.GetRequiredService<SmartMedEngineService>();
            var testCase = new IAMedicalCase
            {
                Nom = "Test",
                Symptomes = "fatigue, fièvre",
                Diagnostic = "",
                Recommandation = "",
                Valide = false
            };

            var response = await engine.DiagnostiquerAsync(testCase);
            Console.WriteLine(" Moteur IA opérationnel. Réponse : " + response);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(" Erreur moteur IA au démarrage : " + ex.Message);
    }
}


// Tâches de démarrage IA (validator + moteur + simulateur)
await app.Services.RunSmartMedStartupTasksAsync(app.Logger);
// Swagger UI structuré
app.UseSmartMedSwaggerUI();

// Middleware global pour gestion des exceptions
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Pipeline HTTPS + Auth
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Mapping des contrôleurs
app.MapControllers();

// Mapping du ChatHub (SignalR)
app.UseCors();
app.MapHub<ChatHub>("/chatHub");

// Démarrage de l’application
app.Run();

// Nécessaire pour les tests d’intégration
public partial class Program { }
