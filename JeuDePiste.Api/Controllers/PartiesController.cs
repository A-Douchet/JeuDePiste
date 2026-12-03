using JeuDePiste.Api.Services;
using JeuDePiste.Shared.DTOs;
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
