using JeuDePiste.Api.Services;
using JeuDePiste.Shared.DTOs.Requetes;
using JeuDePiste.Shared.DTOs.Resultats;
using Microsoft.AspNetCore.Mvc;

namespace JeuDePiste.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartiesController : ControllerBase
    {
        private readonly IPartieService _partieService;

        public PartiesController(IPartieService partieService)
        {
            _partieService = partieService;
        }



        [HttpGet("{partieId:int}/enigme-en-cours")]
        public async Task<ActionResult<EnigmeEnCoursDTO>> ObtenirEnigmeEnCours(int partieId)
        {
            bool partieExistante = await _partieService.PartieExisteAsync(partieId);

            if (!partieExistante)
            {
                return NotFound();
            }

            EnigmeEnCoursDTO? enigmeEnCoursDTO = await _partieService.ObtenirEnigmeEnCoursAsync(partieId);

            if (enigmeEnCoursDTO == null)
            {
                return NoContent();
            }

            return Ok(enigmeEnCoursDTO);
        }

        [HttpPost]
        public async Task<ActionResult<PartieEnCoursDTO>> DemarrerPartie(CreationDePartieDTO creationDePartieDTO)
        {
            int aventureId = creationDePartieDTO.AventureId.Value;
            int? partieId = await _partieService.DemarrerPartieAsync(aventureId);

            if (partieId == null)
            {
                return NotFound();
            }

            PartieEnCoursDTO partieEnCoursDTO = new PartieEnCoursDTO
            {
                PartieId = partieId.Value,
                AventureId = aventureId
            };

            return Created($"/api/parties/{partieId}", partieEnCoursDTO);

        }

    }
}
