using System;
using System.Collections.Generic;

namespace Scrabble2Joueurs.BusinessObjects
{
    public static class Dictionnaire
    {
        private static List<string> lesMots = new List<string>();

        public static void SetLesMots(List<string> desMots)
        {
            lesMots = desMots;
        }

        public static bool ExisteMot(string unMot)
        {
            return lesMots.Exists(m => string.Equals(m, unMot, StringComparison.OrdinalIgnoreCase));
        }
    }
}