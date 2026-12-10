using System.Text;

namespace JeuDePiste.Api.Services
{
    public static class VerificateurReponse
    {
        public static string Normaliser(string texteAAnalyser)
        {
            StringBuilder texteNormalise = new StringBuilder();

            texteAAnalyser = texteAAnalyser.ToLowerInvariant();
            texteAAnalyser = texteAAnalyser.Normalize(NormalizationForm.FormD);

            foreach (var caractere in texteAAnalyser)
            {
                if (char.IsLetterOrDigit(caractere))
                {
                    texteNormalise.Append(caractere);
                }
            }

            return texteNormalise.ToString();
        }

        public static bool EstCorrecte(string reponseDuJoueur, List<string> reponsesAttendues)
        {

            string reponseDuJoueurNormalisee = Normaliser(reponseDuJoueur);

            if (reponseDuJoueurNormalisee == "")
            {
                return false;
            }

            return reponsesAttendues.Any(r => Normaliser(r) == reponseDuJoueurNormalisee);
        }
    }
}
