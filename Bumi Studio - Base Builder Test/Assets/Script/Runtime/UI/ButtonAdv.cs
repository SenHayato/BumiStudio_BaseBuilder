using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class ButtonAdv : Button
    {
        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
            AudioService.Instance.PlaySound(SoundType.Button);
            // Debug.Log($"{name} Di Klik");
        }
    }
}
