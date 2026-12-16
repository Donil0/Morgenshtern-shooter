using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class MenuButton : ReleaseButton
    {
        [FormerlySerializedAs("x"), SerializeField] private MenuAction action;
        [FormerlySerializedAs("c"), SerializeField] private GameObject mainPanel;
        [FormerlySerializedAs("cm"), SerializeField] private GameObject storePanel;

        private enum MenuAction { Play = 1, Shop = 2, Exit = 3 }

        protected override void Release()
        {
            switch (action)
            {
                case MenuAction.Play:
                    SceneManager.LoadScene(SceneNames.Game);
                    break;
                case MenuAction.Shop:
                    storePanel.SetActive(true);
                    mainPanel.SetActive(false);
                    break;
                case MenuAction.Exit:
                    Application.Quit();
                    break;
            }
        }
    }
}
