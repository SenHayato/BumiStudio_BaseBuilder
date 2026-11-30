using UnityEngine;

namespace SenHayato.Runtime
{
    public class BaseManager : Singleton<BaseManager>
    {
        [Header("Grid Component")]
        [SerializeField] private GridManager _gridManager;

        public void PlayModeSetUp()
        {
            _gridManager.gameObject.SetActive(false);
            ApplyGravity();
        }

        private void ApplyGravity()
        {
            Building[] buildings = _gridManager.BasePlace.GetComponentsInChildren<Building>();
            foreach(var build in buildings)
            {
                build.ApplyGravity();
            }
        }
    }
}
