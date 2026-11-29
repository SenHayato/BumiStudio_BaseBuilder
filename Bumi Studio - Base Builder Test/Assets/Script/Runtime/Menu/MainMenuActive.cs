using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class MainMenuActive : Singleton<MainMenuActive>
    {
        public void LoadGameScene()
        {
            SceneLoader.Instance.LoadScene(SceneName.Game);
        }

        public void ExitGame()
        {
            SceneLoader.Instance.ExitApplication();
        }
    }
}
