using UnityEngine;

namespace SenHayato.Runtime
{
    public class BaseManager : Singleton<BaseManager>
    {
        [Header("Grid Component")]
        [SerializeField] private GridManager _gridManager;

        public void PlayModeSetUp()
        {
            GridToggler(false);
            ApplyGravity(true);
        }

        public void GridToggler(bool isToggler)
        {
            _gridManager.gameObject.SetActive(isToggler);
        }

        public void ApplyGravity(bool toggler)
        {
            Building[] buildings = _gridManager.BasePlace.GetComponentsInChildren<Building>();
            foreach(var build in buildings)
            {
                build.ApplyGravity(toggler);
            }
        }
    }
}
