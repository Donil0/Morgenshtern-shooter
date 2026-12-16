using UnityEngine.SceneManagement;

namespace Morgen
{
    internal static class RoundExit
    {
        public static void ReturnToMenu(int coins)
        {
            ProgressStore.CreditRound(coins);
            SceneManager.LoadScene(SceneNames.Menu);
        }
    }
}
