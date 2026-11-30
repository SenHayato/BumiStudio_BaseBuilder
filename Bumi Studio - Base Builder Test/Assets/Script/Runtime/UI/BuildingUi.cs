using UnityEngine;

namespace SenHayato.Runtime
{
    public class BuildingUi : MonoBehaviour
    {
        public void PlayButton()
        {
            GameManager.Instance.ChangeToPreparing();
            BaseManager.Instance.PlayModeSetUp();
        }
    }
}
