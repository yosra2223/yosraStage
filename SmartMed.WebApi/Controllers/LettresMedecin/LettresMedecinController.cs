using Microsoft.AspNetCore.Mvc;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using System.Threading.Tasks;

namespace SmartMed.WebApi.Controllers.LettreMedecin
{
    [ApiController]
    [Route("api/lettres-medecin")]
    [ApiExplorerSettings(GroupName = "LettreMedecin")]
    [Tags("LettreMedecin")]
    public class LettresMedecinController : ControllerBase
    {
        private readonly ILettreMedecinService _service;

        public LettresMedecinController(ILettreMedecinService service)
        {
            _service = service;
        }

        /// <summary>
        /// Crée une nouvelle lettre médicale.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> Create([FromBody] LettreMedecinDto dto)
        {
            var id = await _service.CreateLettreAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, dto);
        }

        /// <summary>
        /// Récupère une lettre médicale par son Id.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GeneralPatientLettreMedecin>> GetById(int id)
        {
            var lettre = await _service.GetLettreByIdAsync(id);
            if (lettre == null)
                return NotFound();

            return Ok(lettre);
        }

        /// <summary>
        /// Liste toutes les lettres d’un patient.
        /// </summary>
        [HttpGet("patient/{idPatient}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> GetByPatient(int idPatient)
        {
            var lettres = await _service.GetLettresByPatientAsync(idPatient);
            return Ok(lettres);
        }

        /// <summary>
        /// Liste toutes les lettres envoyées par un médecin.
        /// </summary>
        [HttpGet("source/{idMedecinSource}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> GetBySource(int idMedecinSource)
        {
            var lettres = await _service.GetLettresBySourceAsync(idMedecinSource);
            return Ok(lettres);
        }

        /// <summary>
        /// Liste toutes les lettres reçues par un médecin.
        /// </summary>
        [HttpGet("destinataire/{idMedecinDestinataire}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> GetByDestinataire(int idMedecinDestinataire)
        {
            var lettres = await _service.GetLettresByDestinataireAsync(idMedecinDestinataire);
            return Ok(lettres);
        }

        /// <summary>
        /// Met à jour une lettre médicale existante.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, [FromBody] LettreMedecinDto dto)
        {
            var updated = await _service.UpdateLettreAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Supprime une lettre médicale.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteLettreAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
