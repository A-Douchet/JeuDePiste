using JeuDePiste.Shared.Models;

namespace JeuDePiste.Api.Models
{
    public class Recompense
    {
        public int Id { get; set; }

        public int EnigmeId { get; set; }

        public Enigme? Enigme { get; set; }

        public TypeDeRecompense TypeDeRecompense { get; set; }

        public string Contenu { get; set; } = string.Empty;

        public bool EstPerdueSiIndiceUtilise { get; set; }

        public bool EstPerdueSiEnigmeNonResolue { get; set; }

    }
}
