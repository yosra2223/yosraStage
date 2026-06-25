using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientCertificat.Commands;
using SmartMed.Application.Metier.PatientCertificat.DTOs;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Queries;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/patientcertificats")]
    [ApiExplorerSettings(GroupName = "patientcertificats")]
    [Tags("patientcertificats")]
    public class PatientCertificatsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientCertificatsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouveau certificat médical pour un patient par un médecin.
        /// </summary>
        /// <param name="dto">Les informations du certificat à créer.</param>
        /// <returns>L'identifiant du certificat créé.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<long>> Create([FromBody] CreateCertificatDto dto)
        {
            try
            {
                var id = await _mediator.Send(new CreateCertificatCommand(dto));
                return Ok(id);
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Récupère un certificat médical par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du certificat.</param>
        /// <returns>Le certificat complet.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CertificatDto>> GetById(int id)
        {
            try
            {
                var certificat = await _mediator.Send(new GetCertificatByIdQuery(id));
                return Ok(certificat);
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Liste tous les certificats associés à un patient donné.
        /// </summary>
        /// <param name="idPatient">Identifiant du patient.</param>
        /// <returns>La liste des certificats du patient.</returns>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<CertificatDto>>> GetByPatient(int idPatient)
        {
            try
            {
                var certificats = await _mediator.Send(new GetCertificatsByPatientQuery(idPatient));
                return Ok(certificats);
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Liste tous les certificats délivrés par un médecin donné.
        /// </summary>
        /// <param name="idMedecin">Identifiant du médecin.</param>
        /// <returns>La liste des certificats délivrés par ce médecin.</returns>
        [HttpGet("medecin/{idMedecin}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<CertificatDto>>> GetByMedecin(int idMedecin)
        {
            try
            {
                var certificats = await _mediator.Send(new GetCertificatsByMedecinQuery(idMedecin));
                return Ok(certificats);
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Met à jour un certificat médical existant.
        /// </summary>
        /// <param name="id">Identifiant du certificat.</param>
        /// <param name="dto">Les nouvelles informations du certificat.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCertificatDto dto)
        {
            try
            {
                await _mediator.Send(new UpdateCertificatCommand(id, dto));
                return Ok(new { success = true });
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }

        /// <summary>
        /// Supprime (ou archive) un certificat médical.
        /// </summary>
        /// <param name="id">Identifiant du certificat.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _mediator.Send(new DeleteCertificatCommand(id));
                return Ok(new { success = true });
            }
            catch (PatientCertificatException ex)
            {
                return StatusCode((int)ex.ErrorCode, ex.Message);
            }
        }
    }
}

