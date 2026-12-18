using JeuDePiste.Shared.DTOs.Requetes;
using JeuDePiste.Shared.DTOs.Resultats;

namespace JeuDePiste.Api.Services
{
    public interface IPartieService
    {
        /// <summary>
        /// Crée une partie de l'aventure choisie par le joueur.
        /// </summary>
        /// <param name="aventureId">L'identifiant de l'aventure.</param>
        /// <returns>L'identifiant de la partie créée ou <c>null</c> si l'aventure n'existe pas.</returns>
        Task<int?> DemarrerPartieAsync(int aventureId);

        /// <summary>
        /// Indique si la partie existe.
        /// </summary>
        /// <param name="partieId">L'identifiant de la partie.</param>
        /// <returns><c>true</c> si elle existe, sinon <c>false</c>.</returns>
        Task<bool> PartieExisteAsync(int partieId);

        /// <summary>
        /// Détermine l'énigme en cours de la partie. La première dans l'ordre de la numérotation des énigmes qui n'est ni passée ni résolue.
        /// </summary>
        /// <param name="partieId">L'identifiant de la partie.</param>
        /// <returns>Le DTO de l'énigme en cours ou <c>null</c> si la partie est terminée.</returns>
        Task<EnigmeEnCoursDTO?> ObtenirEnigmeEnCoursAsync(int partieId);

        /// <summary>
        /// Enregistre la tentative, vérifie la réponse, et met à jour la progression.
        /// </summary>
        /// <param name="partieId">L'identifiant de la partie.</param>
        /// <param name="reponse">La réponse du joueur</param>
        /// <returns>Le résultat de la réponse donnée par le joueur ou <c>null</c> si la partie est terminée.</returns>
        Task<ResultatSuiteReponseDTO?> TraiterReponseJoueurAsync(int partieId, string reponse);

        /// <summary>
        /// Révèle le prochain indice de l'énigme en cours et l'enregistre dans la progression.
        /// </summary>
        /// <param name="partieId">L'identifiant de la partie.</param>
        /// <returns>Le premier indice à ne pas avoir encore été révélé au joueur ou <c>null</c> s'il n'y a pas ou plus d'indices ou si la partie est terminée.</returns>
        Task<ResultatSuiteDemandeIndiceDTO?> TraiterDemandeIndiceAsync(int partieId);
    }
}