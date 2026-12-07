using System;
using UnityEngine;
using UnityEngine.UI;

namespace Tutorial
{
    public class TutorialMask : MonoBehaviour
    {
        [Header("SoftMask (Image + SoftMask) — задаёт «дырку»")]
        [SerializeField] private RectTransform maskArea;

        [Header("Полноэкранный затемняющий слой (Image + SoftMaskable, VisibleOutsideMask)")]
        [SerializeField] private Image dimOverlay;

        [Header("Прозрачный кетчер кликов (Image + Button)")]
        [SerializeField] private RectTransform clickCatcher;
        [SerializeField] private Button clickCatcherButton;

        private RectTransform _canvasRect;
        private Canvas _canvas;
        private Camera _uiCamera;

        public event Action OnMaskClicked;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
            _canvasRect = _canvas.transform as RectTransform;
            if (_canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                _uiCamera = _canvas.worldCamera;

            clickCatcherButton.onClick.AddListener(() => OnMaskClicked?.Invoke());
        }

        public void ShowFullscreen()
        {
            maskArea.sizeDelta = Vector2.one;
            maskArea.anchoredPosition = new Vector2(-10000f, -10000f);
            clickCatcher.sizeDelta = _canvasRect.rect.size;
            clickCatcher.anchoredPosition = Vector2.zero;
            SetClickBlocker(true);
        }

        public void ShowUI(RectTransform target, float padding)
        {
            var c = new Vector3[4];
            target.GetWorldCorners(c);
            ApplyScreenCorners(ToScreen(c), padding);
        }

public void ShowWorld(Transform target, float padding, float fixedSize = 0f)
{
    if (target == null) { ShowFullscreen(); return; }

    var cam = Camera.main;
    if (cam == null) { Debug.LogWarning("[TutorialMask] No camera"); ShowFullscreen(); return; }

    Vector3 min, max;

    if (fixedSize > 0f)
    {
        var half = Vector3.one * (fixedSize * 0.5f);
        min = target.position - half;
        max = target.position + half;
    }
    else
    {
        var col = target.GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            min = col.bounds.min;
            max = col.bounds.max;
        }
        else
        {
            var sr = target.GetComponentInChildren<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                min = sr.bounds.min;
                max = sr.bounds.max;
            }
            else
            {
                min = target.position - Vector3.one * 0.5f;
                max = target.position + Vector3.one * 0.5f;
            }
        }
        
        if ((max - min).sqrMagnitude < 0.0001f)
        {
            min = target.position - Vector3.one * 0.5f;
            max = target.position + Vector3.one * 0.5f;
        }
    }

    float z = target.position.z;
    var worldCorners = new Vector3[4]
    {
        new(min.x, min.y, z), new(max.x, min.y, z),
        new(max.x, max.y, z), new(min.x, max.y, z),
    };
    var screenCorners = new Vector3[4];
    for (int i = 0; i < 4; i++)
        screenCorners[i] = cam.WorldToScreenPoint(worldCorners[i]);
    ApplyScreenCorners(screenCorners, padding);

    Debug.Log($"[TutorialMask] ShowWorld cam={cam.name}, " +
              $"bounds=({min.x:F1},{min.y:F1})..({max.x:F1},{max.y:F1}), " +
              $"pos={maskArea.anchoredPosition}, size={maskArea.sizeDelta}");
}
        
        

        public void SetClickBlocker(bool active)
        {
            clickCatcherButton.interactable = active;
            var img = clickCatcher.GetComponent<Image>();
            if (img != null) img.raycastTarget = active;
        }

        public void Hide()
        {
            maskArea.sizeDelta = Vector2.one;
            maskArea.anchoredPosition = new Vector2(-10000f, -10000f);
            clickCatcher.sizeDelta = Vector2.zero;
            SetClickBlocker(false);
        }
        
        public void HideOverlay()
        {
            dimOverlay.rectTransform.sizeDelta = Vector2.one;
            dimOverlay.rectTransform.anchoredPosition = new Vector2(-10000f, -10000f);
            clickCatcher.sizeDelta = Vector2.zero;
            SetClickBlocker(false);
        }

        private Vector3[] ToScreen(Vector3[] worldOrScreenCorners)
        {
            var result = new Vector3[4];
            for (int i = 0; i < 4; i++)
                result[i] = RectTransformUtility.WorldToScreenPoint(_uiCamera, worldOrScreenCorners[i]);
            return result;
        }

        private void ApplyScreenCorners(Vector3[] screenCorners, float padding)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect, screenCorners[i], _uiCamera, out var lp);
                minX = Mathf.Min(minX, lp.x); maxX = Mathf.Max(maxX, lp.x);
                minY = Mathf.Min(minY, lp.y); maxY = Mathf.Max(maxY, lp.y);
            }
            minX -= padding; maxX += padding; minY -= padding; maxY += padding;

            var center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
            var size   = new Vector2(maxX - minX, maxY - minY) * 1.2f;

            maskArea.sizeDelta = size;
            maskArea.anchoredPosition = center;
            clickCatcher.sizeDelta = size;
            clickCatcher.anchoredPosition = center;
        }
    }
}