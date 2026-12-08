using JeuDePiste.Api.Services;

namespace JeuDePiste.Tests
{
    public class VerificateurReponseTests
    {
        [Fact]
        public void Normaliser_TexteAvecAccent_RetireLesAccents()
        {
            // Arrange

            string texteBrut = "léodagan";
            string texteAttendu = "leodagan";

            // Act

            string texteNormalise = VerificateurReponse.Normaliser(texteBrut);

            // Assert

            Assert.Equal(texteAttendu, texteNormalise);
        }

        [Fact]
        public void Normaliser_TexteAvecMajuscules_TexteEnMinuscule()
        {
            // Arrange

            string texteBrut = "Leodagan";
            string texteAttendu = "leodagan";

            // Act

            string texteNormalise = VerificateurReponse.Normaliser(texteBrut);

            // Assert

            Assert.Equal(texteAttendu, texteNormalise);

        }

        [Fact]
        public void Normaliser_TexteAvecPonctuation_TexteSansPonctuation()
        {
            // Arrange

            string texteBrut = "leodagan??";
            string texteAttendu = "leodagan";

            // Act

            string texteNormalise = VerificateurReponse.Normaliser(texteBrut);

            // Assert

            Assert.Equal(texteAttendu, texteNormalise);
        }

        [Fact]
        public void Normaliser_TexteAvecEspaces_TexteSansEspace()
        {
            // Arrange

            string texteBrut = " leo  dagan    ";
            string texteAttendu = "leodagan";

            // Act

            string texteNormalise = VerificateurReponse.Normaliser(texteBrut);

            // Assert

            Assert.Equal(texteAttendu, texteNormalise);
        }

        [Fact]
        public void Normaliser_TexteAvecUniquementEspaces_ChaineVide()
        {
            // Arrange

            string texteBrut = "    ";

            // Act

            string texteNormalise = VerificateurReponse.Normaliser(texteBrut);

            // Assert

            Assert.Empty(texteNormalise);
        }
    }
}
