using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Abilities
{
    public class AbilityTooltip : MonoBehaviour
    {
        public static AbilityTooltip Instance { get; private set; }

        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private Vector2 offset;

        private RectTransform _panelRect;
        private RectTransform _canvasRect;
        private Canvas _canvas;
        private Camera _uiCamera;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            if (panel != null) _panelRect = panel.GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
            if (_canvas != null)
            {
                _canvasRect = _canvas.transform as RectTransform;
                if (_canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    _uiCamera = _canvas.worldCamera;
            }
            Hide();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Show(AbilityConfig config, RectTransform anchor)
        {
            if (config == null || panel == null || anchor == null) return;

            panel.SetActive(true);

            if (nameText != null) nameText.text = config.DisplayName;
            
            if (costText != null)
            {
                costText.text = $"Мана {config.ManaCost}";
                costText.gameObject.SetActive(true);
            }
            if (cooldownText != null) cooldownText.text = $"КД {config.Cooldown:0.#}с";

            if (descriptionText != null) descriptionText.text = BuildDescription(config);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRect);
            PositionAbove(anchor);
        }

        public void Hide()
        {
            if (panel != null) panel.SetActive(false);
        }

        private void PositionAbove(RectTransform anchor)
        {
            if (_panelRect == null || _canvasRect == null || anchor == null) return;

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRect);
            _panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            _panelRect.anchorMax = new Vector2(0.5f, 0.5f);

            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            Vector3 topCenterWorld = (corners[1] + corners[2]) * 0.5f;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(_uiCamera, topCenterWorld);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect, screenPoint, _uiCamera, out Vector2 localPoint);

            Vector2 panelSize = _panelRect.rect.size;
            Vector2 pivot     = _panelRect.pivot;

            float posX = localPoint.x + (pivot.x - 0.5f) * panelSize.x;
            float posY = localPoint.y + pivot.y * panelSize.y;

            _panelRect.anchoredPosition = new Vector2(posX, posY) + offset;
        }

        private static string BuildDescription(AbilityConfig cfg)
        {
            switch (cfg.Type)
            {
                case AbilityType.DamageOverTime:
                    return $"Наносит <b>{cfg.DotDamagePerSecond}</b> урона в секунду всем врагам <b>{cfg.DotDuration} секунд</b>.";
                case AbilityType.Heal:
                    return $"Лечит чайнику <b>{cfg.HealAmount}</b> ОЗ.";
                default:
                    return "";
            }
        }
    }
}