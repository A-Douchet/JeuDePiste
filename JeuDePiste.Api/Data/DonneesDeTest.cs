using JeuDePiste.Api.Models;
using Microsoft.EntityFrameworkCore;
using JeuDePiste.Shared.Models;

namespace JeuDePiste.Api.Data
{
    public static class DonneesDeTest
    {
        public static async Task InitialiserAsync(ApplicationDbContext context)
        {
            if (await context.Aventures.AnyAsync())
            {
                return;
            }

            Aventure aventure = new Aventure
            {
                Nom = "Les Aventures des chevaliers de la Table ronde",

                Presentation = "Dans ce petit jeu de piste, je vous propose de vous mettre dans la peau d'un chevalier de la Table ronde.",

                DescriptionRegles = """
                Pour chaque énigme, vous avez droit à un indice.
                Vous pouvez faire autant d'essais que vous le souhaitez et si vous ne trouvez pas, vous pouvez passer.
                Chaque bonne réponse trouvée sans indice rapporte une lettre et un chiffre.
                Si elle a été trouvée en utilisant un indice, elle ne rapporte alors qu'une lettre.
                En revanche, si vous passez l'énigme, vous n'obtenez rien du tout.
                
                Le but du jeu est de trouver le mot de l'énigme finale.
                """,

                NombreIndicesParEnigme = 1,

                Enigmes = new List<Enigme>
                {
                new Enigme
                {

                    Numero = 1,

                    Titre = "Les défis de Merlin",

                    Enonce = "Qu'est-ce qui est petit et marron ?",

                            Reponses = new List<string>
                        {
                        "Un marron",
                        "Des marrons",
                        "Les marrons",
                        "Marron",
                        "Marrons"
                        },

                    Indices = new List<string> { "Il pousse sur les arbres." },

                    Recompenses = new List<Recompense>
                    {
                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "G",

                            EstPerdueSiIndiceUtilise = false,

                            EstPerdueSiEnigmeNonResolue = true
                        },

                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "2",

                            EstPerdueSiIndiceUtilise = true,

                            EstPerdueSiEnigmeNonResolue = true
                        }
                    }
                },

                new Enigme
                {
                    Numero = 2,

                    Titre = "Le médaillon d'Ether",

                    Enonce = "Qu'est-ce qui marche à quatre pattes le matin, à quatre pattes à midi et à quatre pattes le soir ?",

                    Reponses = new List<string>
                    {
                        "Un renard",
                        "Des renards",
                        "Les renards",
                        "Renard",
                        "Renards"
                    },

                    Indices = new List<string> { "C'est un animal qu'on dit rusé." },

                    Recompenses = new List<Recompense>
                    {
                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "E",

                            EstPerdueSiIndiceUtilise = false,

                            EstPerdueSiEnigmeNonResolue = true
                        },

                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "4",

                            EstPerdueSiIndiceUtilise = true,

                            EstPerdueSiEnigmeNonResolue = true
                        }
                    }
                },

                new Enigme
                {
                    Numero = 3,

                    Titre = "La menace fantôme",

                    Enonce = "Y voit-on comme à travers quel objet ?",

                    Reponses = new List<string>
                    {
                        "Une pelle",
                        "Pelle"
                    },

                    Indices = new List<string> { "La réponse provient d'une expression. Elle fait référence à un objet qu'on utilise pour creuser." },

                    Recompenses = new List<Recompense>
                    {
                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "R",

                            EstPerdueSiIndiceUtilise = false,

                            EstPerdueSiEnigmeNonResolue = true
                        },

                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "3",

                            EstPerdueSiIndiceUtilise = true,

                            EstPerdueSiEnigmeNonResolue = true
                        }
                    }
                },

                new Enigme
                {
                    Numero = 4,

                    Titre = "Le pédagogue",

                    Enonce = "Qui pense que les tourelles, c'est le nerf de la guerre ?",

                    Reponses = new List<string>
                    {
                        "Léodagan",
                        "Léodagan de Carmélide",
                        "Roi de Carmélide",
                        "Le Roi de Carmélide"
                    },

                    Indices = new List<string> { "Il est le père d'un petit pédestre." },

                    Recompenses = new List<Recompense>
                    {
                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "O",

                            EstPerdueSiIndiceUtilise = false,

                            EstPerdueSiEnigmeNonResolue = true
                        },

                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "1",

                            EstPerdueSiIndiceUtilise = true,

                            EstPerdueSiEnigmeNonResolue = true
                        }
                    }
                },

                new Enigme
                {
                    Numero = 5,

                    Titre = "Le secret de la Table ronde",

                    Enonce = "Quel est le mot à trouver ?",

                    Reponses = new List<string>
                    {
                        "OGRE"
                    },

                    Indices = new List<string> { "Les chiffres indiquent l'ordre des lettres." },

                    Recompenses = new List<Recompense>
                    {
                        new Recompense
                        {
                            TypeDeRecompense = TypeDeRecompense.Texte,

                            Contenu = "Bravo ! Vous avez trouvé la réponse ! Vous faites désormais partie du Clan des semi-croustillants",

                            EstPerdueSiIndiceUtilise = false,

                            EstPerdueSiEnigmeNonResolue = true
                        },
                    }
            },

                },

            };

            context.Aventures.Add(aventure);

            await context.SaveChangesAsync();
        }
    }
}
