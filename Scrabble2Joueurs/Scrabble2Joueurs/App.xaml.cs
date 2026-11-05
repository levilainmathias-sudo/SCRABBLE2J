using System;
using System.Windows;
using Scrabble2Joueurs.BusinessObjects;
using Scrabble2Joueurs.Data;

namespace Scrabble2Joueurs
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                Dictionnaire.SetLesMots(DictionnaireService.GetLesMots());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger le dictionnaire : " + ex.Message);
                Shutdown();
            }
        }
    }
}