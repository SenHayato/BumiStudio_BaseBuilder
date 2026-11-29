using UnityEngine;
using UnityEngine.SceneManagement;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class SceneLoader : SingletonPersistant<SceneLoader>
    {
        public void LoadScene(SceneName sceneName)
        {
            SceneManager.LoadScene(sceneName.ToString());
        }

        public void ExitApplication()
        {
            Application.Quit();
        }
    }

}
