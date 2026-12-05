using RoR2.UI;
using UnityEngine;

namespace LookingGlassExtensions
{
    internal sealed class EnemyCardPosition : MonoBehaviour
    {
        private RectTransform card;
        private RectTransform panel;
        private RectTransform viewport;
        private Vector2 originalPosition;
        private bool positioned;
        private readonly Vector3[] corners = new Vector3[4];

        private void Awake()
        {
            card = transform as RectTransform;
            var canvas = GetComponentInParent<Canvas>();
            viewport = canvas ? canvas.rootCanvas.transform as RectTransform : null;
            var notification = GetComponent<GenericNotification>();
            var content = notification.canvasGroup ? notification.canvasGroup.transform : transform;
            panel = content.Find("Backdrop") as RectTransform;
        }

        private void LateUpdate()
        {
            if (!card || !viewport) return;
            if (!Plugin.Instance.EnemyCardLower.Value)
            {
                Restore();
                return;
            }

            if (!positioned)
            {
                originalPosition = card.anchoredPosition;
                positioned = true;
            }

            var bounds = viewport.rect;
            var measured = panel && panel.rect.width > 0f && panel.rect.height > 0f ? panel : card;
            measured.GetWorldCorners(corners);
            var bottomLeft = viewport.InverseTransformPoint(corners[0]);
            var topRight = viewport.InverseTransformPoint(corners[2]);

            // Align both card types to the same visible bottom edge, growing upward.
            float bottom = bounds.yMin + bounds.height * 0.08f;
            float dy = bottom - bottomLeft.y;
            float dx = bounds.center.x - (bottomLeft.x + topRight.x) * 0.5f;
            var delta = viewport.TransformVector(new Vector3(dx, dy, 0f));
            if (delta.sqrMagnitude > 0.01f)
                card.position += delta;
        }

        private void Restore()
        {
            if (!positioned || !card) return;
            card.anchoredPosition = originalPosition;
            positioned = false;
        }

        private void OnDisable() => Restore();
    }
}
