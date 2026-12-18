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


        // GET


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

        // POST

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

        [HttpPost("{partieId:int}/reponses")]
        public async Task<ActionResult<ResultatSuiteReponseDTO>> EnvoyerReponse(int partieId, ReponseEnigmeDTO reponseEnigmeDTO)
        {
            string reponseJoueur = reponseEnigmeDTO.Reponse;

            bool partieExistante = await _partieService.PartieExisteAsync(partieId);

            if (partieExistante == false)
            {
                return NotFound();
            }

            ResultatSuiteReponseDTO? resultatDTO = await _partieService.TraiterReponseJoueurAsync(partieId, reponseJoueur);

            if (resultatDTO == null)
            {
                return Conflict();
            }

            return Ok(resultatDTO);

        }

        [HttpPost("{partieId:int}/indices")]
        public async Task<ActionResult<ResultatSuiteDemandeIndiceDTO>> DemanderIndice(int partieId)
        {
            bool partieExistante = await _partieService.PartieExisteAsync(partieId);

            if (!partieExistante)
            {
                return NotFound();
            }

            ResultatSuiteDemandeIndiceDTO? indiceDTO = await _partieService.TraiterDemandeIndiceAsync(partieId);

            if (indiceDTO == null)
            {
                return Conflict();
            }

            return Ok(indiceDTO);
        }

    }
}
