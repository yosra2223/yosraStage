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
    [Tags("Cabinets mÃ©dicaux")]
    public class CabinetsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CabinetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>RÃ©cupÃ¨re tous les cabinets mÃ©dicaux.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCabinetsQuery());
            return Ok(result);
        }

        /// <summary>RÃ©cupÃ¨re un cabinet par son ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CabinetDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("L'ID doit Ãªtre supÃ©rieur Ã  0.");

            var result = await _mediator.Send(new GetCabinetByIdQuery(id));
            return Ok(result);
        }

        /// <summary>CrÃ©e un nouveau cabinet mÃ©dical.</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCabinetCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var id = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Erreur interne lors de la création du cabinet.", Details = ex.Message });
            }
        }

        /// <summary>Met Ã  jour les informations dâ€™un cabinet existant.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCabinetCommand command)
        {
            if (id != command.Id)
                return BadRequest("L'ID dans l'URL ne correspond pas Ã  l'ID du corps.");

            var success = await _mediator.Send(command);
            return Ok(new { success = true });
        }

        /// <summary>Supprime un cabinet mÃ©dical par son ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("L'ID doit Ãªtre supÃ©rieur Ã  0.");

            var success = await _mediator.Send(new DeleteCabinetCommand(id));
            return Ok(new { success = true });
        }

        /// <summary>Recherche des cabinets par nom.</summary>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Le paramÃ¨tre 'name' est requis.");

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

