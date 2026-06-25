using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.GeneralPatientReferral.Commands;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Queries;

namespace SmartMed.API.Controllers
{
    [ApiController]
    [Route("api/referrals")]
    [ApiExplorerSettings(GroupName = "Referral")]
    [Tags("Patient Referrals")]
    public class ReferralController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReferralController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ------------------------------------
        // CREATE
        // POST /api/referrals
        // ------------------------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReferralDto dto)
        {
            var command = new CreateReferralCommand();
            var id = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // Query ici
            return Ok();
        }


        // ------------------------------------
        // READ BY ID
        // GET /api/referrals/{id}
        // ------------------------------------
      
        // ------------------------------------
        // READ BY PATIENT
        // GET /api/referrals/patient/{idPatient}
        // ------------------------------------
        [HttpGet("patient/{idPatient:int}")]
        public async Task<ActionResult<IEnumerable<ReferralDto>>> GetByPatient(int idPatient)
        {
            var result = await _mediator.Send(
                new GetReferralsByPatientQuery(idPatient)
            );
            return Ok(result);
        }

        // ------------------------------------
        // READ BY SOURCE
        // GET /api/referrals/source/{idMedecinSource}
        // ------------------------------------
        [HttpGet("source/{idMedecinSource:int}")]
        public async Task<ActionResult<IEnumerable<ReferralDto>>> GetBySource(int idMedecinSource)
        {
            var result = await _mediator.Send(
                new GetReferralsBySourceQuery(idMedecinSource)
            );
            return Ok(result);
        }

        // ------------------------------------
        // READ BY CIBLE
        // GET /api/referrals/cible/{idMedecinCible}
        // ------------------------------------
        [HttpGet("cible/{idMedecinCible:int}")]
        public async Task<ActionResult<IEnumerable<ReferralDto>>> GetByCible(int idMedecinCible)
        {
            var result = await _mediator.Send(
                new GetReferralsByCibleQuery(idMedecinCible)
            );
            return Ok(result);
        }

        // ------------------------------------
        // UPDATE
        // PUT /api/referrals/{id}
        // ------------------------------------
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReferralDto dto)
        {
            await _mediator.Send(new UpdateReferralCommand(id, dto));
            return NoContent();
        }

        // ------------------------------------
        // DELETE
        // DELETE /api/referrals/{id}
        // ------------------------------------
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteReferralCommand(id));
            return NoContent();
        }
    }
}
