using Morgen.Core;
using UnityEngine;

namespace Morgen
{
    internal static class ProgressStore
    {
        // Keep the shipped keys so existing saves survive the refactor.
        private const string BalanceKey = "lola";
        private const string CitiesKey = "lol";

        public static CityProgress Load()
        {
            return new CityProgress(CityCatalog.All,
                PlayerPrefs.GetInt(BalanceKey), PlayerPrefs.GetInt(CitiesKey));
        }

        public static void Save(CityProgress progress)
        {
            PlayerPrefs.SetInt(BalanceKey, progress.Balance);
            PlayerPrefs.SetInt(CitiesKey, progress.Purchased);
        }

        public static void CreditRound(int coins)
        {
            PlayerPrefs.SetInt(BalanceKey, PlayerPrefs.GetInt(BalanceKey) + coins);
        }
    }
}
