using MySql.Data.MySqlClient;

namespace Scrabble2Joueurs.Data
{
    public static class Connexion
    {
        private const string ChaineConnexion =
            "Server=localhost;Port=3306;Database=BDD_SCRABBLE;Uid=root;Pwd=;";

        public static MySqlConnection GetConnexion()
        {
            return new MySqlConnection(ChaineConnexion);
        }
    }
}