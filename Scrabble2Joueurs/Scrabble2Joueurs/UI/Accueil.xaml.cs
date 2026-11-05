using Scrabble2Joueurs.BusinessObjects;
using Scrabble2Joueurs.Data;
using System;
using System.Windows;

namespace Scrabble2Joueurs.UI
{
    public partial class Accueil : Window
    {
        public Accueil()
        {
            InitializeComponent();
            ChargerParties();
        }

        private void ChargerParties()
        {
            try
            {
                dgParties.ItemsSource = PartieDAO.GetLesParties();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger l'historique : " + ex.Message);
            }
        }

        private void btnNouvellePartie_Click(object sender, RoutedEventArgs e)
        {
            Partie fenetre = new Partie();   // la fenêtre UI.Partie
            fenetre.Owner = this;
            fenetre.ShowDialog();            // bloque l'accueil pendant la partie
            ChargerParties();                // rafraîchit l'historique au retour
        }
    }
}