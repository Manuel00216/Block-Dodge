using UnityEngine;
using UnityEngine.EventSystems;

namespace BlockDodge
{
    public sealed class MissionMapScrollRect : UnityEngine.UI.ScrollRect
    {
        private float jumpFrom;
        private float jumpTo;
        private float jumpTime;
        private float jumpDuration;

        public void JumpTo(float position, bool animate)
        {
            StopMovement();
            jumpFrom = Mathf.Clamp01(verticalNormalizedPosition);
            jumpTo = Mathf.Clamp01(position);
            jumpTime = 0f;
            jumpDuration = animate ? Mathf.Lerp(0.30f, 0.67f, Mathf.Abs(jumpTo - jumpFrom)) : 0f;
            if (!animate) verticalNormalizedPosition = jumpTo;
        }

        public override void OnBeginDrag(PointerEventData eventData)
        {
            jumpDuration = 0f;
            base.OnBeginDrag(eventData);
        }

        public override void OnScroll(PointerEventData eventData)
        {
            jumpDuration = 0f;
            base.OnScroll(eventData);
        }

        protected override void LateUpdate()
        {
            if (jumpDuration > 0f)
            {
                jumpTime += Time.unscaledDeltaTime;
                verticalNormalizedPosition = Mathf.SmoothStep(jumpFrom, jumpTo, jumpTime / jumpDuration);
                if (jumpTime >= jumpDuration) jumpDuration = 0f;
            }
            base.LateUpdate();
        }
    }
}
