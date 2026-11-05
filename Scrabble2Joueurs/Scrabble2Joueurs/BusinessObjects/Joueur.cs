using System.Collections.Generic;

namespace Scrabble2Joueurs.BusinessObjects
{
    public class Joueur
    {
        private string nom;
        private List<string> lesMots;
        private int totalPoints;

        public Joueur(string unNom)
        {
            this.nom = unNom;
            this.lesMots = new List<string>();
            this.totalPoints = 0;
        }

        public void AjouterMot(string unMot)
        {
            this.lesMots.Add(unMot);
            this.totalPoints += Utilitaire.PointsMot(unMot);
        }

        public string GetNom() { return this.nom; }
        public int GetTotalPoints() { return this.totalPoints; }
        public int GetNbMots() { return this.lesMots.Count; }
        public List<string> GetLesMots() { return this.lesMots; }

        public string MeilleurMot()
        {
            string meilleur = "";
            int max = -1;
            foreach (string mot in this.lesMots)
            {
                int pts = Utilitaire.PointsMot(mot);
                if (pts > max)
                {
                    max = pts;
                    meilleur = mot;
                }
            }
            return meilleur;
        }
    }
}