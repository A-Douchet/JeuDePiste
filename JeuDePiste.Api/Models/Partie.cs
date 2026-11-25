namespace JeuDePiste.Api.Models
{
    public class Partie
    {
        public int Id { get; set; }

        public int AventureId { get; set; }

        public Aventure? Aventure { get; set; }

        public List<ProgressionEnigme> ProgressionsEnigmes { get; set; } = new List<ProgressionEnigme>();

    }
}
