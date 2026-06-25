using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Queries;
using SmartMed.Infrastructure.Persistance.Audit;
using SmartMed.Infrastructure.Persistance.Fix;

[ApiController]
[Route("api/consultations")]
[ApiExplorerSettings(GroupName = "Consultation")]
[Tags("Consultations")]
public class ConsultationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ConsultationAuditService _auditService;
    private readonly ConsultationFixService _fixService;

    public ConsultationsController(IMediator mediator, ConsultationAuditService auditService, ConsultationFixService fixService)
    {
        _mediator = mediator;
        _auditService = auditService;
        _fixService = fixService;
    }

    /// <summary>
    /// Crée une nouvelle consultation.
    /// </summary>
    /// <remarks>Retourne l'identifiant de la consultation créée. Gère les conflits métier.</remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<int>> Create([FromBody] CreateConsultationCommand command)
    {
        try
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }
        catch (ConsultationConflictException ex)
        {
            return Conflict(new { ex.ConsultationId, ex.Message });
        }
        catch (ConsultationNotFoundException ex)
        {
            return NotFound(new { ex.ConsultationId, ex.Message });
        }
    }

    /// <summary>
    /// Met à jour une consultation existante.
    /// </summary>
    /// <remarks>Vérifie la cohérence de l'identifiant et gère les conflits ou absences.</remarks>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<bool>> Update(int id, [FromBody] UpdateConsultationCommand command)
    {
        if (id != command.Id)
            return BadRequest("L'identifiant ne correspond pas.");

        try
        {
            var success = await _mediator.Send(command);
            return Ok(success);
        }
        catch (ConsultationNotFoundException ex)
        {
            return NotFound(new { ex.ConsultationId, ex.Message });
        }
        catch (ConsultationConflictException ex)
        {
            return Conflict(new { ex.ConsultationId, ex.Message });
        }
    }

    /// <summary>
    /// Supprime une consultation par son identifiant.
    /// </summary>
    /// <remarks>Retourne un booléen indiquant le succès. Lève une exception si la consultation est introuvable.</remarks>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        try
        {
            var success = await _mediator.Send(new DeleteConsultationCommand(id));
            return Ok(success);
        }
        catch (ConsultationNotFoundException ex)
        {
            return NotFound(new { ex.ConsultationId, ex.Message });
        }
    }

    /// <summary>
    /// Récupère toutes les consultations d’un patient.
    /// </summary>
    /// <remarks>Retourne une liste de consultations associées à l’identifiant du patient.</remarks>
    [HttpGet("patient/{patientId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<GeneralConsultationDto>>> GetByPatient(int patientId)
    {
        try
        {
            var result = await _mediator.Send(new GetConsultationsByPatientIdQuery(patientId));
            return Ok(result);
        }
        catch (ConsultationNotFoundException ex)
        {
            return NotFound(new { ex.ConsultationId, ex.Message });
        }
    }

    /// <summary>
    /// Récupère une consultation par son identifiant.
    /// </summary>
    /// <remarks>Retourne les détails complets de la consultation.</remarks>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GeneralConsultationDto>> GetById(int id)
    {
        try
        {
            var result = await _mediator.Send(new GetConsultationByIdQuery(id));
            return Ok(result);
        }
        catch (ConsultationNotFoundException ex)
        {
            return NotFound(new { ex.ConsultationId, ex.Message });
        }
    }

    /// <summary>
    /// Exécute un audit des consultations en base.
    /// </summary>
    /// <remarks>Retourne une liste des anomalies ou incohérences détectées.</remarks>
    [HttpGet("audit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<string>>> RunAudit()
    {
        var result = await _auditService.RunAuditAsync();
        return Ok(result);
    }

    /// <summary>
    /// Corrige les incohérences détectées dans les consultations.
    /// </summary>
    /// <remarks>Retourne une liste des corrections appliquées.</remarks>
    [HttpPost("fix")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<string>>> RunFix()
    {
        var result = await _fixService.RunFixAsync();
        return Ok(result);
    }

    /// <summary>
    /// Prévisualise les corrections à appliquer sur les consultations.
    /// </summary>
    /// <remarks>Retourne une liste des modifications potentielles sans les exécuter.</remarks>
    [HttpGet("fix-preview")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<string>>> PreviewFix()
    {
        var preview = await _fixService.PreviewFixAsync();
        return Ok(preview);
    }

    /// <summary>
    /// Récupère les statistiques des consultations par médecin.
    /// </summary>
    /// <remarks>Retourne les indicateurs liés à l’activité du médecin.</remarks>
    [HttpGet("stats/by-doctor-id/{doctorId}")]
    [ProducesResponseType(typeof(ConsultationStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultationStatsDto>> GetStatsByDoctorId(int doctorId)
    {
        if (doctorId <= 0)
            return BadRequest("Identifiant médecin invalide.");

        var result = await _mediator.Send(new GetConsultationStatsByDoctorIdQuery(doctorId));
        return Ok(result);
    }
}

