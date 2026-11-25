namespace JeuDePiste.Api.Models
{
    public class Enigme
    {
        public int Id { get; set; }

        public int AventureId { get; set; }

        public Aventure? Aventure { get; set; }

        public int Numero { get; set; }

        public string? Titre { get; set; }

        public string Enonce { get; set; } = string.Empty;

        public string? Image { get; set; }

        public List<Recompense> Recompenses { get; set; } = new List<Recompense>();

        public List<string> Reponses { get; set; } = new List<string>();

        public List<string> Indices { get; set; } = new List<string>();

    }
}
