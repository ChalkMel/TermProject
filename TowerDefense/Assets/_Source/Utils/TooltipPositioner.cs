using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public static class TooltipPositioner
    {
        public static void PlaceNearScreenPoint(
            RectTransform panel,
            RectTransform canvasRect,
            Camera uiCamera,
            Vector2 screenPoint,
            Vector2 offset,
            float edgePadding = 8f)
        {
            if (panel == null || canvasRect == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenPoint, uiCamera, out Vector2 localPoint);

            Vector2 desired = localPoint + offset;

            Vector2 canvasSize  = canvasRect.rect.size;
            Vector2 canvasPivot = canvasRect.pivot;
            float minX = -canvasSize.x * canvasPivot.x + edgePadding;
            float maxX =  canvasSize.x * (1f - canvasPivot.x) - edgePadding;
            float minY = -canvasSize.y * canvasPivot.y + edgePadding;
            float maxY =  canvasSize.y * (1f - canvasPivot.y) - edgePadding;

            Vector2 panelSize  = panel.rect.size;
            Vector2 panelPivot = panel.pivot;

            float px = Mathf.Clamp(desired.x,
                minX + panelSize.x * panelPivot.x,
                maxX - panelSize.x * (1f - panelPivot.x));
            float py = Mathf.Clamp(desired.y,
                minY + panelSize.y * panelPivot.y,
                maxY - panelSize.y * (1f - panelPivot.y));

            panel.anchoredPosition = new Vector2(px, py);
        }

        public static void PlaceAboveAnchor(
            RectTransform panel,
            RectTransform canvasRect,
            Camera uiCamera,
            RectTransform anchor,
            Vector2 offsetFromAnchor)
        {
            if (panel == null || canvasRect == null || anchor == null) return;

            LayoutRebuilder.ForceRebuildLayoutImmediate(panel);

            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);

            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            Vector3 topCenterWorld = (corners[1] + corners[2]) * 0.5f;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, topCenterWorld);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenPoint, uiCamera, out Vector2 localPoint);

            Vector2 panelSize = panel.rect.size;
            Vector2 pivot     = panel.pivot;

            float posX = localPoint.x + offsetFromAnchor.x + (pivot.x - 0.5f) * panelSize.x;
            float posY = localPoint.y + offsetFromAnchor.y + pivot.y * panelSize.y;

            panel.anchoredPosition = new Vector2(posX, posY);
        }
    }
}