using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Authentication.Register;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.CabinetPlanning.Exceptions;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Consultations.Exceptions;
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
    /// Middleware global pour intercepter, formater et journaliser les exceptions métier.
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
                _logger.LogWarning(ex, "Jour déjà fermé : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Jour déjà fermé", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (DayAlreadyInstantiatedException ex)
            {
                _logger.LogWarning(ex, "Jour déjà instancié : {Date}", ex.Message);
                await LogAndRespond(context, ex, HttpStatusCode.Conflict, "Jour déjà instancié", new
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
            catch (InvalidShiftTimeException ex)
            {
                _logger.LogWarning(ex, "Heures de shift invalides.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Heures de shift invalides", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (InvalidPeriodException ex)
            {
                _logger.LogWarning(ex, "Période invalide.");
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Période invalide", new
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
                _logger.LogWarning(ex, "Ressource non trouvée.");
                await LogAndRespond(context, ex, HttpStatusCode.NotFound, "Ressource non trouvée", new
                {
                    message = ex.Message,
                    traceId = context.TraceIdentifier
                });
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning(ex, "Violation métier.");
                await LogAndRespond(context, ex, HttpStatusCode.Forbidden, "Violation métier", new
                {
                    message = ex.Message,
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
                _logger.LogWarning(ex, "Erreur d’enregistrement : {Message} (Code: {Code})", ex.Message, ex.ErrorCode);
                await LogAndRespond(context, ex, HttpStatusCode.BadRequest, "Erreur d’enregistrement", new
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception interceptée dans le middleware.");
                await LogAndRespond(context, ex, HttpStatusCode.InternalServerError, "Erreur interne lors de l’analyse", new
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
                CreatedAt = DateTime.UtcNow,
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
                timestamp = DateTime.UtcNow,
                details = extra
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorPayload));
        }
    }
}
