using JeuDePiste.Shared.Models;

namespace JeuDePiste.Api.Models
{
    public class ProgressionEnigme
    {
        public int Id { get; set; }

        public int PartieId { get; set; }

        public Partie? Partie { get; set; }

        public int EnigmeId { get; set; }

        public Enigme? Enigme { get; set; }

        public StatutEnigme Statut { get; set; }

        public int NombreIndicesUtilises { get; set; }

        public int NombreTentatives { get; set; }
    }
}
