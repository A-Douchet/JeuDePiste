namespace JeuDePiste.Shared.DTOs
{
    public class EnigmeEnCoursDTO
    {
        public class EnigmeDTO
        {
            public int Numero { get; set; }

            public string? Titre { get; set; }

            public string Enonce { get; set; } = string.Empty;

            public string? Image { get; set; }

            public int NombreIndices { get; set; }

            public List<string> IndicesDejaReveles { get; set; } = new List<string>();
        }
    }

}

