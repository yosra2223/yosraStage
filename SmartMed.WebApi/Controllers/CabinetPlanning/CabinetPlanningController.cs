using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using SmartMed.Application.Metier.CabinetPlanning.DTOs;
using SmartMed.Application.Metier.CabinetPlanning.Queries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.WebApi.Controllers.CabinetPlanning
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Tags("CabinetPlanning")]
    [ApiExplorerSettings(GroupName = "CabinetPlanning")]
    public class CabinetPlanningController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CabinetPlanningController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée une période de planning avec des horaires définis.
        /// </summary>
        [HttpPost("schedule-period")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSchedulePeriod([FromBody] CreateSchedulePeriodCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Crée un jour unique avec un shift spécifique.
        /// </summary>
        [HttpPost("schedule-day")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSingleDayWithShift([FromBody] CreateSingleDayWithShiftCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Configure les shifts annuels pour un cabinet.
        /// </summary>
        [HttpPost("schedule-annual")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAnnualShiftConfiguration([FromBody] CreateAnnualShiftConfigurationCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Ajoute un jour de fermeture exceptionnelle.
        /// </summary>
        [HttpPost("day-off")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddDayOff([FromBody] AddDayOffCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Récupère le statut complet du jour en cours pour un cabinet.
        /// </summary>
        [HttpGet("status-today/{cabinetId}")]
        [ProducesResponseType(typeof(FullDayDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FullDayDetailsDto>> GetTodayStatus(int cabinetId)
        {
            var result = await _mediator.Send(new GetTodayFullStatusQuery(cabinetId));
            return Ok(result);
        }

        /// <summary>
        /// Génère automatiquement les shifts des week-ends pour une année.
        /// </summary>
        [HttpPost("schedule-weekends")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ScheduleWeekends([FromBody] ScheduleWeekendRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateWeekendShiftsForYearCommand(
                request.CabinetId,
                request.Year,
                request.OpenTime,
                request.CloseTime,
                request.DayName,
                request.Repos
            );

            await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Récupère le calendrier complet d’un cabinet, avec statut quotidien.
        /// </summary>
        [HttpGet("{cabinetId}/calendar")]
        [ProducesResponseType(typeof(List<CabinetCalendarDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CabinetCalendarDto>>> GetCabinetCalendar(
            int cabinetId,
            [FromQuery] DateOnly? startDate,
            [FromQuery] DateOnly? endDate,
            [FromQuery] int? month,
            [FromQuery] int? year)
        {
            try
            {
                var query = new GetCabinetCalendarQuery(cabinetId, startDate, endDate, month, year);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}

