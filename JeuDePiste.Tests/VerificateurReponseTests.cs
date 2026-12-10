using JeuDePiste.Api.Services;

namespace JeuDePiste.Tests
{
    public class VerificateurReponseTests
    {

        // Normaliser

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

        // Est Correcte
        
        [Fact]
        public void EstCorrecte_PremiereBonneReponseAccepteeDeLaListe_True()
        {
            // Arrange

            string reponseJoueur = "Léodagan";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.True(reponseValide);
        }

        [Fact]
        public void EstCorrecte_DeuxiemeBonneReponseAccepteeDeLaListe_True()
        {
            // Arrange

            string reponseJoueur = "Le Roi de Carmélide";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.True(reponseValide);

        }

        [Fact]
        public void EstCorrecte_MauvaiseReponse_False()
        {
            // Arrange

            string reponseJoueur = "Perceval";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.False(reponseValide);

        }

        [Fact]
        public void EstCorrecte_ReponseVide_False()
        {
            // Arrange

            string reponseJoueur = "";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide", "!?" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.False(reponseValide);
        }

        [Fact]
        public void EstCorrecte_BonneReponseEcriteDifferemment_True()
        {
            // Arrange

            string reponseJoueur = "leodagan";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.True(reponseValide);
        }

        [Fact]
        public void EstCorrecte_BonneReponseMaisIncomplete_False()
        {
            // Arrange

            string reponseJoueur = "Léo";
            List<string> reponsesAcceptees = new List<string>() { "Léodagan", "Le Roi de Carmélide" };

            // Act

            bool reponseValide = VerificateurReponse.EstCorrecte(reponseJoueur, reponsesAcceptees);

            // Assert

            Assert.False(reponseValide);
        }

    }
}
