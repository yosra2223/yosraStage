using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Patients.Commands;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Queries;

namespace SmartMed.WebApi.Controllers.Patient
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "Patient")]
    public class PatientController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Récupère le Patient par CIN OR Telephone Or CNSS
        /// </summary>
        [HttpGet("search-identifiers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SearchByIdentifiers(string value)
        {
            var result = await _mediator.Send(new SearchPatientsByIdentifiersQuery(value));

            if (result == null || !result.Any())
                return NotFound("Aucun patient trouvé pour ce critère (CIN, CNSS ou Téléphone).");

            return Ok(result);
        }

        /// <summary>
        /// Récupère la liste des patients par nom.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SearchPatients(string nom)
        {
            var result = await _mediator.Send(new SearchPatientsQuery(nom));

            if (result == null || !result.Any())
                return NotFound("Aucun patient trouvé pour ce critère.");

            return Ok(result);
        }

        /// <summary>
        /// Récupère un patient par son identifiant ID.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var result = await _mediator.Send(new GetPatientByIdQuery(id));
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Ajoute un nouveau patient.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePatient([FromBody] GeneralPatientDto dto)
        {
            var id = await _mediator.Send(new CreatePatientCommand(dto));
            return CreatedAtAction(nameof(GetPatientById), new { id }, dto);
        }

        /// <summary>
        /// Met à jour un patient existant.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] UpdatePatientCommand command)
        {
            if (id != command.Id)
                return BadRequest("L'ID dans l'URL ne correspond pas à l'ID du corps.");

            var success = await _mediator.Send(command);
            return NoContent();
        }


        /// <summary>
        /// Supprime un patient.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var success = await _mediator.Send(new DeletePatientCommand(id));
            return success ? NoContent() : NotFound();
        }

        /// <summary>
        /// Désactive un patient (Enabled = false).
        /// </summary>
        [HttpPut("{id}/disable")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DisablePatient(int id)
        {
            var success = await _mediator.Send(new DisablePatientCommand(id));
            return success ? NoContent() : NotFound();
        }

        /// <summary>
        /// Affecte un cabinet à un patient (Affecter le patient pour un autre Medcin).
        /// </summary>
        [HttpPut("{id}/cabinet/{cabinetId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignCabinet(int id, int cabinetId)
        {
            var success = await _mediator.Send(new AssignCabinetToPatientCommand(id, cabinetId));
            return success ? NoContent() : NotFound();
        }

        /// <summary>
        /// Récupère le dossier complet d’un patient.
        /// </summary>
        [HttpGet("{id}/dossier")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientDossier(int id)
        {
            var result = await _mediator.Send(new GetPatientDossierQuery(id));
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("cabinet/{cabinetId}/patients")]
        public async Task<ActionResult<List<GeneralPatientDto>>> GetPatientsByCabinet(int cabinetId)
        {
            var result = await _mediator.Send(new GetAllPatientsByCabinetIdQuery(cabinetId));
            return Ok(result);
        }

    }
}
