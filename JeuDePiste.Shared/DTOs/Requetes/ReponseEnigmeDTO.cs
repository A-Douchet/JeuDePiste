using System.ComponentModel.DataAnnotations;

namespace JeuDePiste.Shared.DTOs.Requetes
{
    public class ReponseEnigmeDTO
    {
        [Required]
        public string Reponse { get; set; } = string.Empty;

    }
}
