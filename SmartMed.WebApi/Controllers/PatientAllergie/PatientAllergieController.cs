using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Application.Metier.PatientAllergie.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/patientallergie")]
    [ApiExplorerSettings(GroupName = "PatientAllergie")]
    [Tags("PatientAllergie")]
    public class PatientAllergieController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientAllergieController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<long>> Create([FromBody] CreatePatientAllergieDto dto)
        {
            try { return Ok(await _mediator.Send(new CreatePatientAllergieCommand(dto))); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientAllergieDto>> GetById(int id)
        {
            try { return Ok(await _mediator.Send(new GetPatientAllergieByIdQuery(id))); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpGet("patient/{idPatient}")]
        public async Task<ActionResult<IEnumerable<PatientAllergieDto>>> GetByPatient(int idPatient)
        {
            return Ok(await _mediator.Send(new GetPatientAllergiesByPatientQuery(idPatient)));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientAllergieDto dto)
        {
            try { await _mediator.Send(new UpdatePatientAllergieCommand(id, dto)); return Ok(); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try { await _mediator.Send(new DeletePatientAllergieCommand(id)); return Ok(); }
            catch (PatientAllergieException ex) { return StatusCode(ex.ErrorCode, ex.Message); }
        }
    }
}
