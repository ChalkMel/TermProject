using System.Text;
using EnemySystem.Auras;
using TMPro;
using UnityEngine;

namespace EnemySystem
{
    public class EnemyTooltip : MonoBehaviour
    {
        public static EnemyTooltip Instance { get; private set; }

        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Vector2 screenOffset = new Vector2(0f, 80f);

        private RectTransform _panelRect;
        private RectTransform _canvasRect;
        private Canvas _canvas;
        private Camera _uiCamera;

        private EnemyRuntime _current;
        private float _lastHp = -1f;
        private string _effectsBlock = "";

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

        public void Show(EnemyRuntime enemy)
        {
            if (enemy == null || !enemy.IsAlive) return;
            _current    = enemy;
            _lastHp     = -1f;
            _effectsBlock = BuildEffectsBlock(enemy);
            if (panel != null) panel.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            _current = null;
            _effectsBlock = "";
            if (panel != null) panel.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_current == null) return;
            if (!_current.IsAlive) { Hide(); return; }
            Refresh();
            Position();
        }

        private void Refresh()
        {
            if (_current == null) return;
            if (Mathf.Abs(_current.CurrentHealth - _lastHp) < 0.01f) return;
            _lastHp = _current.CurrentHealth;

            if (nameText != null) nameText.text = _current.DisplayName;

            if (statsText != null)
            {
                var sb = new StringBuilder(128);
                sb.AppendLine($"ОЗ: {Mathf.CeilToInt(_current.CurrentHealth)} / {Mathf.CeilToInt(_current.MaxHealth)}");
                sb.AppendLine($"Урон: {_current.Damage:F1}");
                sb.AppendLine($"Скорость: {_current.Speed:F1}");
                sb.Append($"Награда: {_current.Reward}");

                if (!string.IsNullOrEmpty(_effectsBlock))
                    sb.Append(_effectsBlock);

                statsText.text = sb.ToString();
            }
        }

        private static string BuildEffectsBlock(EnemyRuntime enemy)
        {
            if (enemy == null) return "";

            var auras = enemy.GetComponentsInChildren<EnemyAuraEmitter>(includeInactive: false);
            if (auras == null || auras.Length == 0) return "";

            var sb = new StringBuilder();
            foreach (var aura in auras)
            {
                if (aura == null) continue;
                string text = aura.GetDisplayText();
                if (string.IsNullOrEmpty(text)) continue;

                if (sb.Length == 0) sb.AppendLine().AppendLine("<b>Эффекты:</b>");
                sb.AppendLine($"• {text}");
            }
            return sb.ToString();
        }

        private void Position()
        {
            if (_panelRect == null || _canvasRect == null || _current == null) return;
            if (Camera.main == null) return;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(_current.transform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect, screenPos, _uiCamera, out Vector2 localPoint);
            _panelRect.anchoredPosition = localPoint + screenOffset;
        }
    }
}