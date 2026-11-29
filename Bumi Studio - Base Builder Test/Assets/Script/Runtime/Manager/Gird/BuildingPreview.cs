
using UnityEngine;

namespace SenHayato.Runtime
{
    public class BuildingPreview : MonoBehaviour
    {
        [SerializeField] private Color validColor = Color.green;
        [SerializeField] private Color invalidColor = Color.red;

        private SpriteRenderer[] renderers;

        private void Awake()
        {
            renderers = GetComponentsInChildren<SpriteRenderer>();
        }

        public void SetValidity(bool isValid)
        {
            Color color = isValid ? validColor : invalidColor;

            foreach (var renderer in renderers)
            {
                renderer.color = color;
            }
        }
    }
}
