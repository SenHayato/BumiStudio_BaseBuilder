using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class BootLoader : MonoBehaviour
    {
        private void Start()
        {
            Invoke(nameof(BootStart), 0.15f);
        }
        
        private void BootStart()
        {
            SceneLoader.Instance.LoadScene(SceneName.Menu);
        }
    }
}
