using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientDocument.Commands;
using SmartMed.Application.Metier.PatientDocument.Queries;
using SmartMed.Application.Metier.PatientDocument.DTOs;

namespace SmartMed.API.Controllers.Metier
{
    [ApiController]
    [Route("api/patient-documents")]
    [ApiExplorerSettings(GroupName = "PatientDocument")]
    public class PatientDocumentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientDocumentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouveau document médical pour un patient.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] PatientDocumentDto dto)
        {
            var id = await _mediator.Send(
                new CreatePatientDocumentCommand(dto)
            );

            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        /// <summary>
        /// Retourne un document médical par son identifiant.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDocumentDto>> GetById(int id)
        {
            var result = await _mediator.Send(
                new GetPatientDocumentByIdQuery(id)
            );

            return Ok(result);
        }

        /// <summary>
        /// Liste les documents médicaux d’un patient.
        /// </summary>
        [HttpGet("patient/{idPatient:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PatientDocumentDto>>> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(
                new GetPatientDocumentsByPatientQuery(idPatient)
            );

            return Ok(result);
        }

        /// <summary>
        /// Liste les documents médicaux liés à une consultation.
        /// </summary>
        [HttpGet("consultation/{idConsultation:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PatientDocumentDto>>> GetByConsultation(int idConsultation)
        {
            var result = await _mediator.Send(
                new GetPatientDocumentsByConsultationQuery(idConsultation)
            );

            return Ok(result);
        }

        /// <summary>
        /// Liste les documents médicaux créés par un médecin.
        /// </summary>
        [HttpGet("medecin/{idMedecin:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PatientDocumentDto>>> GetByMedecin(int idMedecin)
        {
            var result = await _mediator.Send(
                new GetPatientDocumentsByMedecinQuery(idMedecin)
            );

            return Ok(result);
        }

        /// <summary>
        /// Met à jour un document médical.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] PatientDocumentDto dto)
        {
            await _mediator.Send(
                new UpdatePatientDocumentCommand(id, dto)
            );

            return NoContent();
        }

        /// <summary>
        /// Supprime un document médical.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(
                new DeletePatientDocumentCommand(id)
            );

            return NoContent();
        }
    }
}
