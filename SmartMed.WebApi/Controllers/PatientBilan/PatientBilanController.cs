using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientBilan.Commands;
using SmartMed.Application.Metier.PatientBilan.Queries;

namespace SmartMed.WebApi.Controllers.PatientBilan
{
    [ApiController]
    [Route("api/PatientBilan")]
    [ApiExplorerSettings(GroupName = "PatientBilan")]
    [Tags("PatientBilan")]
    public class PatientBilanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientBilanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée un nouveau bilan médical pour un patient.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        /// 
        /// POST /api/PatientBilan
        /// {
        ///   "idPatient": 15,
        ///   "nomPatient": "Kayla",
        ///   "idMedecin": 3,
        ///   "nomMedecin": "Dr. Dupont",
        ///   "idConsultation": 22,
        ///   "typeBilan": "Sanguin",
        ///   "dateBilan": "2025-12-17",
        ///   "resultat": "Analyse normale",
        ///   "nomLaboratoire": "Lab Santé",
        ///   "numTelLaboratoire": "+216 71 000 000"
        /// }
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateBilanCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Récupère un bilan médical par son identifiant unique.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetBilanByIdQuery(id));
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Récupère tous les bilans d’un patient.
        /// </summary>
        [HttpGet("patient/{idPatient}")]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(new GetListBilansByPatientQuery(idPatient));
            return Ok(result);
        }

        /// <summary>
        /// Récupère tous les bilans liés à une consultation.
        /// </summary>
        [HttpGet("consultation/{idConsultation}")]
        public async Task<IActionResult> GetByConsultation(int idConsultation)
        {
            var result = await _mediator.Send(new GetListBilansByConsultationQuery(idConsultation));
            return Ok(result);
        }

        /// <summary>
        /// Récupère tous les bilans réalisés par un médecin.
        /// </summary>
        [HttpGet("medecin/{idMedecin}")]
        public async Task<IActionResult> GetByMedecin(int idMedecin)
        {
            var result = await _mediator.Send(new GetListBilansByMedecinQuery(idMedecin));
            return Ok(result);
        }

        /// <summary>
        /// Met à jour un bilan existant.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBilanCommand command)
        {
            // Forcer l'ID dans la Command
            // command = command with { Id = id };
            command.Id = id;


            await _mediator.Send(command);
            return Ok("Bilan mis à jour avec succès");
        }

        /// <summary>
        /// Supprime ou archive un bilan par son identifiant.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] DeleteMode mode = DeleteMode.Archive)
        {
            await _mediator.Send(new DeleteOrArchiveBilanCommand(id, mode, User?.Identity?.Name));
            return Ok(mode == DeleteMode.Archive
                ? "Bilan archivé avec succès"
                : "Bilan supprimé avec succès");
        }
    }
}
