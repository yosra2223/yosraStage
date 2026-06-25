using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.Cabinets.Commands;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Exceptions;
using SmartMed.Application.Metier.Cabinets.Queries;

namespace SmartMed.WebApi.Controllers.Cabinet
{
    [ApiController]
    [Route("api/cabinets")]
    [ApiExplorerSettings(GroupName = "Cabinet")]
    [Tags("Cabinets médicaux")]
    public class CabinetsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CabinetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Récupère tous les cabinets médicaux.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCabinetsQuery());
            return Ok(result);
        }

        /// <summary>Récupère un cabinet par son ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CabinetDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("L'ID doit être supérieur à 0.");

            var result = await _mediator.Send(new GetCabinetByIdQuery(id));
            return Ok(result);
        }

        /// <summary>Crée un nouveau cabinet médical.</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCabinetCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
        }

        /// <summary>Met à jour les informations d’un cabinet existant.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCabinetCommand command)
        {
            if (id != command.Id)
                return BadRequest("L'ID dans l'URL ne correspond pas à l'ID du corps.");

            var success = await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>Supprime un cabinet médical par son ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("L'ID doit être supérieur à 0.");

            var success = await _mediator.Send(new DeleteCabinetCommand(id));
            return NoContent();
        }

        /// <summary>Recherche des cabinets par nom.</summary>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Le paramètre 'name' est requis.");

            var all = await _mediator.Send(new GetAllCabinetsQuery());
            var filtered = all
                .Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!filtered.Any())
                throw new CabinetNotFoundException(-1);

            return Ok(filtered);
        }
    }
}
