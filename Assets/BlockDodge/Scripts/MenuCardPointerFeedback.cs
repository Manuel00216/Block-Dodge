using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace BlockDodge
{
    public sealed class MenuCardPointerFeedback : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [NonSerialized] public Action<bool> HoverChanged;
        [NonSerialized] public Action<bool> PressChanged;

        public void OnPointerEnter(PointerEventData eventData)
        {
            bool mouseOrPen = eventData is ExtendedPointerEventData extended
                ? extended.pointerType == UIPointerType.MouseOrPen
                : eventData.pointerId < 0;
            HoverChanged?.Invoke(mouseOrPen);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            HoverChanged?.Invoke(false);
            PressChanged?.Invoke(false);
        }

        public void OnPointerDown(PointerEventData eventData) => PressChanged?.Invoke(true);
        public void OnPointerUp(PointerEventData eventData) => PressChanged?.Invoke(false);
    }
}
