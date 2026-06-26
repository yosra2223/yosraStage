using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.PatientAllergie.Commands;
using SmartMed.Application.Metier.PatientAllergie.Queries;

namespace SmartMed.WebApi.Controllers.PatientAllergie
{
   

    [ApiController]
    [Route("api/PatientAllergie")]
    [ApiExplorerSettings(GroupName = "PatientAllergie")]
    [Tags("PatientAllergie")]
    public class PatientAllergieController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientAllergieController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Crée une nouvelle allergie pour un patient.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        /// 
        /// POST /api/PatientAllergie
        /// {
        ///   "allergie": {
        ///     "idPatient": 15,
        ///     "nomPatient": "Kayla",
        ///     "typeAllergie": "medicament",
        ///     "substance": "Ibuprofen",
        ///     "reaction": "Éruption cutanée",
        ///     "gravite": "Modérée"
        ///   }
        /// }
        /// </remarks>
        /// <param name="command">Commande contenant les informations de l’allergie.</param>
        /// <returns>Retourne l’Id de l’allergie créée.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreatePatientAllergieCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Récupère une allergie par son identifiant unique.
        /// </summary>
        /// <param name="id">Identifiant de l’allergie.</param>
        /// <returns>Retourne l’allergie correspondante si elle existe.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetPatientAllergieByIdQuery(id));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Récupère toutes les allergies d’un patient.
        /// </summary>
        /// <param name="idPatient">Identifiant du patient.</param>
        /// <returns>Retourne la liste des allergies du patient.</returns>
        [HttpGet("patient/{idPatient}")]
        public async Task<IActionResult> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(new GetAllergiesByPatientQuery(idPatient));
            return Ok(result);
        }

        /// <summary>
        /// Met à jour une allergie existante.
        /// </summary>
        /// <param name="id">Identifiant de l’allergie à mettre à jour.</param>
        /// <param name="command">Commande contenant les nouvelles informations.</param>
        /// <returns>Retourne un message de confirmation si la mise à jour réussit.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientAllergieCommand command)
        {
            // Forcer l'ID dans la Command
            command.Id = id;

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return Ok("Allergie mise à jour avec succès");
        }

        /// <summary>
        /// Supprime une allergie par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant de l’allergie à supprimer.</param>
        /// <returns>Retourne un message de confirmation si la suppression réussit.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeletePatientAllergieCommand(id));

            if (!result)
                return NotFound();

            return Ok("Allergie supprimée avec succès");
        }
    }
}
