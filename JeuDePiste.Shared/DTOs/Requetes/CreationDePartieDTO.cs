using System.ComponentModel.DataAnnotations;

namespace JeuDePiste.Shared.DTOs.Requetes
{
    public class CreationDePartieDTO
    {
        [Required]
        public int? AventureId { get; set; }

    }
}
