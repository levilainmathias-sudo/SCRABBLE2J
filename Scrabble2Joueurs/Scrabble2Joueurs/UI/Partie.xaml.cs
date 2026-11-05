using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Scrabble2Joueurs.BusinessObjects;
using Scrabble2Joueurs.Data;

namespace Scrabble2Joueurs.UI
{
    public partial class Partie : Window
    {
        private const int NB_MOTS_MAX = 10;
        private const int NB_LETTRES = 7;

        private const string SacLettres =
            "AAAAAAAAABBCCDDDEEEEEEEEEEEEEEEFFGGHHIIIIIIIIJKLLLLLMMMNNNNNNOOOOOOPPQRRRRRRSSSSSSTTTTTTUUUUUUVVWXYZ";

        private Random alea = new Random();
        private Joueur joueur1;
        private Joueur joueur2;
        private Joueur joueurCourant;
        private string lettresTirees;
        private Label[] tuiles;

        public Partie()
        {
            InitializeComponent();
            tuiles = new Label[] { L1, L2, L3, L4, L5, L6, L7 };
            ZoneJeu.IsEnabled = false;
            Saisie.IsEnabled = false;
        }

        private void btnCommencer_Click(object sender, RoutedEventArgs e)
        {
            string nom1 = txtNomJ1.Text.Trim();
            string nom2 = txtNomJ2.Text.Trim();

            if (nom1 == "" || nom2 == "")
            {
                MessageBox.Show("Veuillez saisir le prénom des deux joueurs.");
                return;
            }

            joueur1 = new Joueur(nom1);
            joueur2 = new Joueur(nom2);
            joueurCourant = (alea.Next(2) == 0) ? joueur1 : joueur2;

            lblNomJ1.Content = nom1;
            lblNomJ2.Content = nom2;
            lstMotsJ1.Items.Clear();
            lstMotsJ2.Items.Clear();
            txtResultat.Text = "";

            AfficherScores();
            TirerLettres();
            AfficherTour();

            DebutPartie.IsEnabled = false;
            ZoneJeu.IsEnabled = true;
            Saisie.IsEnabled = true;
            txtMot.Focus();
        }

        private void TirerLettres()
        {
            lettresTirees = "";
            for (int i = 0; i < NB_LETTRES; i++)
            {
                char lettre = SacLettres[alea.Next(SacLettres.Length)];
                lettresTirees += lettre;
                tuiles[i].Content = lettre.ToString();
            }
        }

        private void AfficherScores()
        {
            lblScoreJ1.Content = "Score : " + joueur1.GetTotalPoints();
            lblScoreJ2.Content = "Score : " + joueur2.GetTotalPoints();
        }

        private void AfficherTour()
        {
            lblTour.Content = "Tour de " + joueurCourant.GetNom() + " : ";
        }

        private void btnValider_Click(object sender, RoutedEventArgs e)
        {
            string mot = txtMot.Text.Trim().ToUpper();

            if (mot == "")
            {
                MessageBox.Show("Veuillez saisir un mot.");
                return;
            }

            if (!MotPossible(mot))
            {
                MessageBox.Show("Le mot doit être composé uniquement avec les lettres tirées, "
                              + "chacune utilisée au plus autant de fois qu'elle apparaît.");
                return;
            }
            if (!Dictionnaire.ExisteMot(mot))
            {
                MessageBox.Show("Ce mot n'existe pas dans le dictionnaire du Scrabble.");
                return;
            }

            joueurCourant.AjouterMot(mot);
            string ligne = mot + " (" + Utilitaire.PointsMot(mot) + " pts)";
            if (joueurCourant == joueur1)
                lstMotsJ1.Items.Add(ligne);
            else
                lstMotsJ2.Items.Add(ligne);

            AfficherScores();
            txtMot.Clear();

            if (joueur1.GetNbMots() == NB_MOTS_MAX && joueur2.GetNbMots() == NB_MOTS_MAX)
            {
                TerminerPartie();
                return;
            }

            joueurCourant = (joueurCourant == joueur1) ? joueur2 : joueur1;
            TirerLettres();
            AfficherTour();
            txtMot.Focus();
        }

        private bool MotPossible(string mot)
        {
            List<char> disponibles = new List<char>(lettresTirees);
            foreach (char c in mot)
            {
                if (!disponibles.Remove(c))
                    return false;
            }
            return true;
        }

        private void TerminerPartie()
        {
            Saisie.IsEnabled = false;
            DebutPartie.IsEnabled = true;

            int p1 = joueur1.GetTotalPoints();
            int p2 = joueur2.GetTotalPoints();

            // Enregistrement de la partie en base
            // (BusinessObjects.Partie car "Partie" désigne ici cette fenêtre)
            BusinessObjects.Partie laPartie =
                new BusinessObjects.Partie(DateTime.Today, joueur1.GetNom(), joueur2.GetNom(), p1, p2);
            try
            {
                PartieDAO.AjouterPartie(laPartie);
            }
            catch (Exception ex)
            {
                MessageBox.Show("La partie n'a pas pu être enregistrée : " + ex.Message);
            }

            if (p1 == p2)
            {
                txtResultat.Text = "Égalité parfaite avec " + p1 + " points chacun !";
                return;
            }

            Joueur gagnant = (p1 > p2) ? joueur1 : joueur2;
            string meilleur = gagnant.MeilleurMot();

            txtResultat.Text = "Gagnant : " + gagnant.GetNom() + " avec " + gagnant.GetTotalPoints() + " points\n"
                             + "Ses mots : " + string.Join(", ", gagnant.GetLesMots()) + "\n"
                             + "Meilleur mot : " + meilleur + " (" + Utilitaire.PointsMot(meilleur) + " pts)";
        }
    }
}