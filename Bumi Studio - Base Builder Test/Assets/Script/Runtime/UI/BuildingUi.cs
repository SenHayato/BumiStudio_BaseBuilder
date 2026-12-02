using TMPro;
using UnityEngine;
using System.Linq;

namespace SenHayato.Runtime
{
    public class BuildingUi : Singleton<BuildingUi>
    {
        [SerializeField] private GameObject _buildingPanel;
        [SerializeField] private TextMeshProUGUI _buildText;
        [SerializeField] private GameObject _coreButton;
        [SerializeField] private GameObject _baseTransform;
        public void PlayButton()
        {
            if (!CheckCore())
                return;
                
            GameManager.Instance.ChangeToPreparing();
            BaseManager.Instance.PlayModeSetUp();
        }

        public void HudToggler(bool toggler, bool isCore)
        {
            _buildingPanel.SetActive(toggler);
            _coreButton.SetActive(isCore);
        }

        public bool CheckCore()
        {
            GameObject[] core = _baseTransform.GetComponentsInChildren<Transform>()
                    .Where(t => t.CompareTag("Core")).Select(t => t.gameObject).ToArray();
            if (core.Length == 1)
            {
                _buildText.enabled = false;
                return true;
            }
            else
            {
                _buildText.text = "Taruh 1 Core!";
                _buildText.enabled = true;
                return false;
            }
        }
    }
}
