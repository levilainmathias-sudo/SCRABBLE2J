using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json;

namespace Scrabble2Joueurs.Data
{
    public static class DictionnaireService
    {
        private const string UrlApi = "http://localhost:8000/api/mots?min=1&max=7";
        private const int LONGUEUR_MAX = 7;

        /// <summary>
        /// Interroge l'API et retourne les mots de 7 lettres maximum
        /// </summary>
        public static List<string> GetLesMots()
        {
            List<string> lesMots = new List<string>();

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(UrlApi);
            request.Timeout = 60000;

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new Exception("L'API a répondu : " + response.StatusDescription);
                }

                string json;
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    json = reader.ReadToEnd();
                }

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement racine = doc.RootElement;

                    // Le JSON est soit { "mots": [...] }, soit directement un tableau [...]
                    JsonElement tableau = (racine.ValueKind == JsonValueKind.Object)
                        ? racine.GetProperty("mots")
                        : racine;

                    foreach (JsonElement element in tableau.EnumerateArray())
                    {
                        // Chaque élément est soit une chaîne "ABAC", soit un objet { "mot": "ABAC", ... }
                        string mot = (element.ValueKind == JsonValueKind.String)
                            ? element.GetString()
                            : element.GetProperty("mot").GetString();

                        if (!string.IsNullOrEmpty(mot) && mot.Length <= LONGUEUR_MAX)
                        {
                            lesMots.Add(mot.ToUpper());
                        }
                    }
                }
            }
            return lesMots;
        }
    }
}