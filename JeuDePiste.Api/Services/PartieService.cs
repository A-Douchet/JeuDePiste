using JeuDePiste.Api.Data;
using JeuDePiste.Api.Models;
using JeuDePiste.Shared.DTOs.Resultats;
using JeuDePiste.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace JeuDePiste.Api.Services
{
    public class PartieService : IPartieService
    {
        private readonly ApplicationDbContext _dbContext;

        public PartieService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int?> DemarrerPartieAsync(int aventureId)
        {
            if (!await _dbContext.Aventures.AnyAsync(a => a.Id == aventureId))
            {
                return null;
            }

            Partie nouvellePartie = new Partie
            {
                AventureId = aventureId,
            };

            _dbContext.Parties.Add(nouvellePartie);
            await _dbContext.SaveChangesAsync();

            return nouvellePartie.Id;
        }

        public Task<bool> PartieExisteAsync(int partieId)
        {
            return _dbContext.Parties.AnyAsync(p => p.Id == partieId);
        }

        public async Task<EnigmeEnCoursDTO?> ObtenirEnigmeEnCoursAsync(int partieId)
        {
            var (enigmeEnCours, progressionEnigme) = await TrouverEnigmeEnCoursAsync(partieId);

            if (enigmeEnCours == null)
            {
                return null;
            }

            List<string> indices = new List<string>();

            if (progressionEnigme != null)
            {
                int nombreIndicesReveles = progressionEnigme.NombreIndicesUtilises;

                for (int i = 0; i < nombreIndicesReveles; i++)
                {
                    string indiceAAjouter = enigmeEnCours.Indices[i];
                    indices.Add(indiceAAjouter);
                }
            }

            EnigmeEnCoursDTO enigmeEnCoursDTO = new EnigmeEnCoursDTO
            {
                Numero = enigmeEnCours.Numero,

                Titre = enigmeEnCours.Titre,

                Enonce = enigmeEnCours.Enonce,

                Image = enigmeEnCours.Image,

                NombreIndices = enigmeEnCours.Indices.Count(),

                IndicesDejaReveles = indices
            };

            return enigmeEnCoursDTO;

        }

        public async Task<ResultatSuiteReponseDTO?> TraiterReponseJoueurAsync(int partieId, string reponse)
        {
            var (enigmeEnCours, progression) = await TrouverEnigmeEnCoursAsync(partieId);

            if (enigmeEnCours == null)
            {
                return null;
            }

            progression = ObtenirOuCreerProgression(partieId, enigmeEnCours, progression);

            progression.NombreTentatives++;

            bool reponseCorrecte = VerificateurReponse.EstCorrecte(reponse, enigmeEnCours.Reponses);

            if (reponseCorrecte)
            {
                progression.Statut = StatutEnigme.Resolue;
            }

            await _dbContext.SaveChangesAsync();

            return new ResultatSuiteReponseDTO { EstCorrecte = reponseCorrecte };
        }

        public async Task<ResultatSuiteDemandeIndiceDTO?> TraiterDemandeIndiceAsync(int partieId)
        {
            var (enigmeEnCours, progression) = await TrouverEnigmeEnCoursAsync(partieId);

            if (enigmeEnCours == null)
            {
                return null;
            }

            progression = ObtenirOuCreerProgression(partieId, enigmeEnCours, progression);

            int nombreIndicesDispos = enigmeEnCours.Indices.Count();
            int nombreIndicesUtilises = progression.NombreIndicesUtilises;

            if (nombreIndicesUtilises >= nombreIndicesDispos)
            {
                return null;
            }

            string indice = enigmeEnCours.Indices[nombreIndicesUtilises];

            ResultatSuiteDemandeIndiceDTO resultat = new ResultatSuiteDemandeIndiceDTO { Indice = indice };

            progression.NombreIndicesUtilises++;
            await _dbContext.SaveChangesAsync();

            return resultat;
        }

        // Private

        private async Task<(Enigme? enigme, ProgressionEnigme? progression)> TrouverEnigmeEnCoursAsync(int partieId)
        {
            var partie = await _dbContext.Parties.FirstOrDefaultAsync(p => p.Id == partieId);

            if (partie == null)
            {
                return (null, null);
            }

            List<Enigme> enigmes = await _dbContext.Enigmes
                .Where(e => e.AventureId == partie.AventureId)
                .OrderBy(e => e.Numero)
                .ToListAsync();

            List<ProgressionEnigme> progressionsEnigmes = await _dbContext.ProgressionsEnigmes
                .Where(p => p.PartieId == partieId)
                .ToListAsync();

            // L'énigme en cours est la première, dans l'ordre des numéros, qui n'est ni résolue ni passée.

            Enigme? enigmeEnCours = null;
            ProgressionEnigme? progressionEnigme = null;

            foreach (var enigme in enigmes)
            {
                progressionEnigme = progressionsEnigmes.FirstOrDefault(p => p.EnigmeId == enigme.Id);

                if (progressionEnigme == null || progressionEnigme.Statut == StatutEnigme.EnCours)
                {
                    enigmeEnCours = enigme;
                    break;
                }
            }

            if (enigmeEnCours == null)
            {
                return (null, null);
            }

            return (enigmeEnCours, progressionEnigme);
        }

        private ProgressionEnigme ObtenirOuCreerProgression(int partieId, Enigme enigme, ProgressionEnigme? progression)
        {
            if (progression == null)
            {
                progression = new ProgressionEnigme
                {
                    PartieId = partieId,
                    EnigmeId = enigme.Id,
                    Statut = StatutEnigme.EnCours,
                    NombreIndicesUtilises = 0,
                    NombreTentatives = 0
                };

                _dbContext.ProgressionsEnigmes.Add(progression);
            }

            return progression;
        }

    }
}

