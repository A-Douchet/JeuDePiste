using System.ComponentModel.DataAnnotations;

namespace JeuDePiste.Shared.DTOs
{
    public class CreationDePartieDTO
    {
        [Required]
        public int? AventureId { get; set; }

    }
}
