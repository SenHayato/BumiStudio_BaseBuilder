using UnityEngine;

namespace SenHayato.Runtime
{
    public class MainMenuActive : Singleton<MainMenuActive>
    {
        public void LoadGameScene()
        {
            SceneLoader.Instance.LoadScene(SenHayato.Core.SceneName.Game);
        }

        public void ExitGame()
        {
            SceneLoader.Instance.ExitApplication();
        }
    }
}
