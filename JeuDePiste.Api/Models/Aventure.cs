namespace JeuDePiste.Api.Models
{
    public class Aventure
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Presentation { get; set; } = string.Empty;

        public string DescriptionRegles { get; set; } = string.Empty;

        public int NombreIndicesParEnigme { get; set; }

        public List<Partie> Parties { get; set; } = new List<Partie>();

        public List<Enigme> Enigmes { get; set; } = new List<Enigme>();
    }
}
