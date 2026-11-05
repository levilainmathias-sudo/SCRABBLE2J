using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Scrabble2Joueurs.BusinessObjects;

namespace Scrabble2Joueurs.Data
{
    public static class PartieDAO
    {
        public static List<Partie> GetLesParties()
        {
            List<Partie> lesParties = new List<Partie>();

            using (MySqlConnection conn = Connexion.GetConnexion())
            {
                conn.Open();
                string sql = "SELECT id, datePartie, nomJoueur1, nomJoueur2, scoreJoueur1, scoreJoueur2 " +
                             "FROM PARTIE ORDER BY datePartie DESC, id DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        Partie p = new Partie();
                        p.Id = rd.GetInt32("id");
                        p.DatePartie = rd.GetDateTime("datePartie");
                        p.NomJoueur1 = rd.GetString("nomJoueur1");
                        p.NomJoueur2 = rd.GetString("nomJoueur2");
                        p.ScoreJoueur1 = rd.GetInt32("scoreJoueur1");
                        p.ScoreJoueur2 = rd.GetInt32("scoreJoueur2");
                        lesParties.Add(p);
                    }
                }
            }
            return lesParties;
        }

        public static void AjouterPartie(Partie unePartie)
        {
            using (MySqlConnection conn = Connexion.GetConnexion())
            {
                conn.Open();
                string sql = "INSERT INTO PARTIE (datePartie, nomJoueur1, nomJoueur2, scoreJoueur1, scoreJoueur2) " +
                             "VALUES (@date, @nom1, @nom2, @score1, @score2)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@date", unePartie.DatePartie);
                    cmd.Parameters.AddWithValue("@nom1", unePartie.NomJoueur1);
                    cmd.Parameters.AddWithValue("@nom2", unePartie.NomJoueur2);
                    cmd.Parameters.AddWithValue("@score1", unePartie.ScoreJoueur1);
                    cmd.Parameters.AddWithValue("@score2", unePartie.ScoreJoueur2);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}