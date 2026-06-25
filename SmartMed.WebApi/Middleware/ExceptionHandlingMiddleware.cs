using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.CabinetPlanning.Exceptions;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Exceptions;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Exceptions;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.ExamenPhysique.Exceptions;
using SmartMed.Application.Metier.GeneralPatientReferral.Exceptions;
using SmartMed.Application.Metier.GeneralUnit.Exceptions;
using SmartMed.Application.Metier.HistoriqueMedical.Exceptions;
using SmartMed.Application.Metier.LettreMedecin.Exceptions;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Note.Exceptions;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.Exceptions;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Persistance.Services;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using CabinetNotFoundException = SmartMed.Application.Metier.Cabinets.Exceptions.CabinetNotFoundException;

namespace SmartMed.WebApi.Middleware
{
    /// <summary>
    /// Middleware global pour intercepter, formater et journaliser les exceptions m�tier.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DayAlreadyClosedException ex)
            {
                _logger.LogWarning(ex, "Jour d�j� ferm� : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Jour d�j� ferm�", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (DayAlreadyInstantiatedException ex)
            {
                _logger.LogWarning(ex, "Jour d�j� instanci� : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Jour d�j� instanci�", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ScheduleNotFoundException ex)
            {
                _logger.LogWarning(ex, "Planning introuvable : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Planning introuvable", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (HistoriqueException ex)
            {
                _logger.LogWarning(ex, "Historique médical introuvable : {Message}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Historique médical introuvable", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }

            catch (InvalidShiftTimeException ex)
            {
                _logger.LogWarning(ex, "Heures de shift invalides.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Heures de shift invalides", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (UnitException ex)
            {
                _logger.LogWarning(ex, "Erreur GeneralUnit détectée : {ErrorCode}", ex.ErrorCode);
                await LogAndRespond(context, ex,
                    ex.ErrorCode == UnitErrorCode.UnitNotFound ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest,
                    "Erreur GeneralUnit",
                    new
                    {
                        message = ex.Message,
                        errorCode = ex.ErrorCode.ToString(),
                        traceId = context.TraceIdentifier
                    });
            }

            catch (ReferralException ex)
            {
                _logger.LogWarning(ex, "Erreur Referral : {ErrorCode}", ex.ErrorCode);

                var statusCode = ex.ErrorCode switch
                {
                    ReferralErrorCode.ReferralNotFound => HttpStatusCode.NotFound,
                    ReferralErrorCode.PatientNotFound => HttpStatusCode.NotFound,
                    ReferralErrorCode.MedecinSourceNotFound => HttpStatusCode.NotFound,
                    ReferralErrorCode.MedecinCibleNotFound => HttpStatusCode.NotFound,

                    ReferralErrorCode.ValidationError => HttpStatusCode.BadRequest,

                    _ => HttpStatusCode.InternalServerError
                };

                await LogAndRespond(
                    context,
                    ex,
                    statusCode,
                    "Erreur sur le module Patient Referral",
                    new
                    {
                        errorCode = ex.ErrorCode.ToString(),
                        message = ex.Message,
                        traceId = context.TraceIdentifier
                    }
                );
            }
            catch (InvalidPeriodException ex)
            {
                _logger.LogWarning(ex, "P�riode invalide.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "P�riode invalide", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ShiftOverlapException ex)
            {
                _logger.LogWarning(ex, "Conflit de shift : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Conflit de shift", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (PatientNotFoundException ex)
            {
                _logger.LogWarning(ex, "Patient introuvable : {Patient}", ex.PatientId);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Patient introuvable", new
                {
                    patientId = ex.PatientId,
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (HistoriqueNotFoundException ex)
            {
                _logger.LogWarning(ex, "Historique médical introuvable : {Message}", ex.Message);

                await LogAndRespond(
                    context,
                    ex,
                    HttpStatusCode.NotFound,
                    "Historique médical introuvable",
                    new
                    {
                        message = ex.Message,
                        traceId = context.TraceIdentifier
                    });
            }

            catch (CabinetNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cabinet introuvable : {Cabinet}", ex.CabinetId);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Cabinet introuvable", new
                {
                    cabinetId = ex.CabinetId,
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "Ressource non trouv�e.");
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Ressource non trouv�e", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning(ex, "Violation m�tier.");
                await LogAndRespond(context, ex, HttpStatusCode.Forbidden, "Violation m�tier", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (TypeMedicamentException ex)
            {
                _logger.LogWarning(ex, "Type Médicament introuvable : {Message}", ex.Message);

                await LogAndRespond(
                    context,
                    ex,
                    HttpStatusCode.NotFound,
                    "Type Médicament introuvable",
                    new
                    {
                        message = ex.Message,
                        traceId = context.TraceIdentifier
                    });
            }
            catch (TraitmentTypeException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Type de Traitement introuvable : {Message}",
                    ex.Message
                );

                await LogAndRespond(
                    context,
                    ex,
                    HttpStatusCode.NotFound,
                    "Type de Traitement introuvable",
                    new
                    {
                        message = ex.Message,
                        errorCode = ex.ErrorCode,
                        traceId = context.TraceIdentifier
                    });
            }

            catch (InvalidCredentialException ex)
            {
                _logger.LogWarning(ex, "Identifiants invalides.");
                await LogAndRespond(context, ex, HttpStatusCode.Unauthorized, "Identifiants invalides", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Erreur de validation.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Erreur de validation", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (RegistrationException ex)
            {
                _logger.LogWarning(ex, "Erreur d�enregistrement : {Message} (Code: {Code})", ex.Message, ex.ErrorCode);
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Erreur d�enregistrement", new
                {
                    errorCode = ex.ErrorCode,
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ConsultationNotFoundException ex)
            {
                _logger.LogWarning(ex, "Consultation introuvable : {Id}", ex.ConsultationId);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Consultation introuvable", new
                {
                    consultationId = ex.ConsultationId,
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ConsultationConflictException ex)
            {
                _logger.LogWarning(ex, "Conflit de consultation : {Id}", ex.ConsultationId);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Conflit de consultation", new
                {
                    consultationId = ex.ConsultationId,
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Acc�s non autoris�.");
                await LogAndRespond(context, ex, HttpStatusCode.Forbidden, "Acc�s non autoris�", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (NoteNotFoundException ex)
            {
                _logger.LogWarning(ex, "Note introuvable : {Id}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Note introuvable", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
           
            catch (NoteAlreadyExistsException ex)
            {
                _logger.LogWarning(ex, "Note d�j� existante.");
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Note d�j� existante", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (InvalidNoteUpdateException ex)
            {
                _logger.LogWarning(ex, "Mise � jour invalide.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Mise � jour invalide", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (NoteDeletionException ex)
            {
                _logger.LogWarning(ex, "Suppression impossible.");
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Suppression impossible", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (LettreMedecinException ex)
            {
                _logger.LogWarning(ex, "Erreur LettreMedecin : {ErrorCode}", ex.ErrorCode);

                var statusCode = ex.ErrorCode switch
                {
                    LettreMedecinErrorCode.LettreNotFound => HttpStatusCode.NotFound,
                    LettreMedecinErrorCode.PatientNotFound => HttpStatusCode.NotFound,
                    LettreMedecinErrorCode.MedecinSourceNotFound => HttpStatusCode.NotFound,
                    LettreMedecinErrorCode.MedecinDestinataireNotFound => HttpStatusCode.NotFound,
                    LettreMedecinErrorCode.MedecinIdentique => HttpStatusCode.BadRequest,
                    LettreMedecinErrorCode.LettreAlreadyArchived => HttpStatusCode.Conflict,
                    LettreMedecinErrorCode.LettreNotPortable => HttpStatusCode.BadRequest,
                    LettreMedecinErrorCode.DocumentMissing => HttpStatusCode.NotFound,
                    LettreMedecinErrorCode.DocumentInvalidPath => HttpStatusCode.BadRequest,
                    LettreMedecinErrorCode.DocumentTooLarge => HttpStatusCode.BadRequest,
                    LettreMedecinErrorCode.ValidationError => HttpStatusCode.BadRequest,
                    LettreMedecinErrorCode.UnauthorizedAccess => HttpStatusCode.Forbidden,
                    LettreMedecinErrorCode.DatabaseError => HttpStatusCode.InternalServerError,
                    _ => HttpStatusCode.InternalServerError
                };

                await LogAndRespond(context, ex, statusCode, "Erreur sur le module LettreMedecin", new
                {
                    errorCode = ex.ErrorCode.ToString(),
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }



            catch (InvalidExamenPhysiqueUpdateException ex)
            {
                _logger.LogWarning(ex, "Mise � jour invalide (ExamenPhysique).");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Mise � jour invalide", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ExamenPhysiqueDeletionException ex)
            {
                _logger.LogWarning(ex, "Suppression impossible (ExamenPhysique).");
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Suppression impossible", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (ExamenPhysiqueNotFoundException ex)
            {
                _logger.LogWarning(ex, "Examen physique introuvable.");
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Examen physique introuvable", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (MessageException ex)
            {
                _logger.LogWarning(ex, "Erreur Message : {ErrorCode}", ex.ErrorCode);

                var statusCode = ex.ErrorCode switch
                {
                    MessageErrorCode.MessageNotFound => HttpStatusCode.NotFound,
                    MessageErrorCode.AttachmentNotFound => HttpStatusCode.NotFound,
                    MessageErrorCode.MessageAlreadyRead => HttpStatusCode.BadRequest,
                    MessageErrorCode.ValidationError => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError
                };

                await LogAndRespond(context, ex, statusCode, "Erreur sur le module Message", new
                {
                    errorCode = ex.ErrorCode.ToString(),
                    message = ex.Message, 
                    traceId = context.TraceIdentifier
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception intercept�e dans le middleware.");
                await LogAndRespond(context, ex, HttpStatusCode.InternalServerError, "Erreur interne lors de l�analyse", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
        }


        private async Task LogAndRespond(HttpContext context, Exception ex, HttpStatusCode statusCode, string message, object? extra = null)
        {
            var errorLogger = context.RequestServices.GetRequiredService<AppErrorLogger>();

            var appError = new AppError
            {
                Code = (int)statusCode,
                Title = message,
                Message = ex.Message,
                Description = ex.GetType().Name,
                Source = ex.TargetSite?.DeclaringType?.Name,
                StackTrace = ex.StackTrace,
                CreatedAt = DateTime.Now,
                UserId = context.User?.FindFirst("sub")?.Value,
                RequestPath = context.Request.Path
            };

            await errorLogger.LogAsync(appError);

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            var errorPayload = new
            {
                error = message,
                status = (int)statusCode,
                path = context.Request.Path,
                timestamp = DateTime.Now,
                details = extra
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorPayload));
        }
    }
}
