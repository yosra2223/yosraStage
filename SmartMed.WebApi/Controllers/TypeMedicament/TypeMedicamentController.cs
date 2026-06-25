using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Queries;

namespace SmartMed.WebApi.Controllers.ConfigCabinetTypesMedicaments
{
    /// <summary>
    /// Gestion des types de médicaments configurés par cabinet
    /// </summary>
    [ApiController]
    [Route("api/types-medicaments")]
    [ApiExplorerSettings(GroupName = "TypesMedicaments")]
    [Tags("TypesMedicaments")]
    public class TypeMedicamentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TypeMedicamentController(IMediator mediator)
            => _mediator = mediator;

        /// <summary>Créer un nouveau type de médicament</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TypeMedicamentDto dto)
        {
            try
            {
                var id = await _mediator.Send(new CreateTypeMedicamentCommand
                {
                    Type = dto.Type,
                    Description = dto.Description,
                    IdCabinet = dto.IdCabinet
                });
                return CreatedAtAction(nameof(GetById), new { id }, new { id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Obtenir un type de médicament par son ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new GetTypeMedicamentByIdQuery(id));
                return result is null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>Obtenir tous les types de médicaments</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _mediator.Send(new GetAllTypesMedicamentsQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Obtenir les types de médicaments d'un cabinet</summary>
        [HttpGet("cabinet/{idCabinet}")]
        public async Task<IActionResult> GetByCabinet(int idCabinet)
        {
            try
            {
                var result = await _mediator.Send(new GetTypesMedicamentsByCabinetQuery(idCabinet));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Mettre à jour un type de médicament</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TypeMedicamentDto dto)
        {
            try
            {
                var success = await _mediator.Send(new UpdateTypeMedicamentCommand
                {
                    Id = id,
                    Type = dto.Type,
                    Description = dto.Description,
                    IdCabinet = dto.IdCabinet
                });
                return success ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Supprimer un type de médicament</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _mediator.Send(new DeleteTypeMedicamentCommand { Id = id });
                return success ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
