using System;

namespace Scrabble2Joueurs.BusinessObjects
{
    public class Partie
    {
        public int Id { get; set; }
        public DateTime DatePartie { get; set; }
        public string NomJoueur1 { get; set; }
        public string NomJoueur2 { get; set; }
        public int ScoreJoueur1 { get; set; }
        public int ScoreJoueur2 { get; set; }

        public Partie() { }

        public Partie(DateTime uneDate, string nom1, string nom2, int score1, int score2)
        {
            this.DatePartie = uneDate;
            this.NomJoueur1 = nom1;
            this.NomJoueur2 = nom2;
            this.ScoreJoueur1 = score1;
            this.ScoreJoueur2 = score2;
        }
    }
}