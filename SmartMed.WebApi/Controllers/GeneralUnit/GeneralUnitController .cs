using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.GeneralUnit.Commands;
using SmartMed.Application.Metier.GeneralUnit.Queries;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/unites")]
    [ApiExplorerSettings(GroupName = "GeneralUnit")]
    [Tags("Config Cabinet Unités")]
    public class GeneralUnitController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GeneralUnitController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // --------------------------------------
        // CREATE
        // POST: api/unites
        // --------------------------------------
        /// <summary>
        /// cree un untie cabinet 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]        // Création réussie
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Erreur de validation ou mauvaise requête
        [ProducesResponseType(StatusCodes.Status404NotFound)]   // Cabinet ou ressource non trouvée
        [ProducesResponseType(StatusCodes.Status409Conflict)]   // Conflit (unité déjà existante)
        public async Task<IActionResult> Create([FromBody] CreateUnitCommand command)
        {
            var unitId = await _mediator.Send(command);
            return Ok(new { Id = unitId, Message = "Unité créée avec succès" });
        }

        // --------------------------------------
        // GET BY ID
        // GET: api/unites/{id}
        // --------------------------------------
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetUnitByIdQuery(id));
            return Ok(result);
        }

        // --------------------------------------
        // GET BY CABINET
        // GET: api/unites/cabinet/{idCabinet}
        // --------------------------------------
        [HttpGet("cabinet/{idCabinet}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByCabinet(int idCabinet)
        {
            var result = await _mediator.Send(new GetUnitsByCabinetQuery(idCabinet));
            return Ok(result);
        }

        // --------------------------------------
        // GET ALL
        // GET: api/unites
        // --------------------------------------
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUnitsQuery());
            return Ok(result);
        }

        // --------------------------------------
        // UPDATE
        // PUT: api/unites/{id}
        // --------------------------------------
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUnitCommand command)
        {
            command.Id = id;
            var updated = await _mediator.Send(command);

            if (!updated)
                return BadRequest("Erreur lors de la mise à jour.");

            return Ok("Unité mise à jour avec succès.");
        }

        // --------------------------------------
        // DELETE
        // DELETE: api/unites/{id}
        // --------------------------------------
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _mediator.Send(new DeleteUnitCommand(id));

            if (!deleted)
                return BadRequest("Erreur lors de la suppression.");

            return Ok("Unité supprimée avec succès.");
        }
    }
}
