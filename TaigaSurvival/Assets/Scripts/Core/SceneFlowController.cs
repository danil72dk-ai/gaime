using UnityEngine;
using UnityEngine.SceneManagement;

namespace TaigaSurvival.Core
{
    public class SceneFlowController : MonoBehaviour
    {
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string gameplaySceneName = "Main";

        public string GameplaySceneName => gameplaySceneName;
        public string MainMenuSceneName => mainMenuSceneName;

        public void LoadGameplay() => SceneManager.LoadScene(gameplaySceneName);

        public void LoadMainMenu() => SceneManager.LoadScene(mainMenuSceneName);

        public void QuitGame()
        {
            Debug.Log("Taiga: Survival quitting game.");
            Application.Quit();
        }
    }
}
