using System.Text;
using Core.Effects;
using Core.Input;
using EnemySystem.Auras;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EnemySystem
{
    public class EnemyTooltip : MonoBehaviour
    {
        public static EnemyTooltip Instance { get; private set; }

        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Vector2 screenOffset = new Vector2(0f, 80f);
        [SerializeField] private float edgePadding = 8f;

        private RectTransform _panelRect;
        private RectTransform _canvasRect;
        private Canvas _canvas;
        private Camera _uiCamera;

        private EnemyRuntime _current;
        private string _lastFullText = "";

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

        public void Toggle(EnemyRuntime enemy)
        {
            if (enemy == null) return;
            if (_current == enemy) { Hide(); return; }
            Show(enemy);
        }

        public void Show(EnemyRuntime enemy)
        {
            if (enemy == null || !enemy.IsAlive) return;

            if (_current != null && _current != enemy)
                SetAuraVisuals(_current, false);

            _current = enemy;
            _lastFullText = "";
            if (panel != null) panel.SetActive(true);

            SetAuraVisuals(enemy, true);
            Refresh();
            PositionOnce(enemy);
        }

        public void Hide()
        {
            if (_current != null) SetAuraVisuals(_current, false);
            _current = null;
            _lastFullText = "";
            if (panel != null) panel.SetActive(false);
        }
        
        private static void SetAuraVisuals(EnemyRuntime enemy, bool on)
        {
            if (enemy == null) return;
            var visuals = enemy.GetComponentsInChildren<AuraVisual>(includeInactive: true);
            for (int i = 0; i < visuals.Length; i++)
            {
                var v = visuals[i];
                if (v == null) continue;
                if (on) v.Show(); else v.Hide();
            }
        }

        private void LateUpdate()
        {
            if (_current == null) return;
            if (!_current.IsAlive) { Hide(); return; }
            Refresh();
        }

        private void Refresh()
        {
            if (_current == null) return;
            if (nameText != null) nameText.text = _current.DisplayName;
            if (statsText == null) return;

            string full = BuildFullText(_current);
            if (full == _lastFullText) return;
            _lastFullText = full;
            statsText.text = full;
        }
        
        private void Update()
        {
            var input = InputReader.Instance;
            if (input == null) return;

            if (_current != null && input.CancelDown)
            {
                Hide();
                return;
            }

            if (_current == null) return;
            if (!input.ClickDown) return;

            if (InputReader.IsPointerOverUI()) return;

            var cam = Camera.main;
            if (cam == null) return;

            Vector2 world = cam.ScreenToWorldPoint(input.Point);
            if (IsEnemyAt(world)) return;

            Hide();
        }

        private static string BuildFullText(EnemyRuntime enemy)
        {
            var sb = new StringBuilder(256);

            sb.AppendLine($"ОЗ: {Mathf.CeilToInt(enemy.CurrentHealth)} / {Mathf.CeilToInt(enemy.MaxHealth)}");
            sb.AppendLine($"Урон: {enemy.Damage:F1}");
            sb.AppendLine($"Скорость: {enemy.Speed:F1}");
            sb.Append($"Награда: {enemy.Reward}");

            if (enemy.Status != null)
            {
                bool header = false;

                if (enemy.Status.IsStunned)
                {
                    sb.AppendLine().AppendLine("<b>Эффекты:</b>");
                    sb.AppendLine($"• Стан: {enemy.Status.StunRemaining:F1}с");
                    header = true;
                }

                foreach (var effect in enemy.Status.GetActiveEffects())
                {
                    if (effect is not IDescribableEffect d) continue;
                    string text = d.GetDisplayText();
                    if (string.IsNullOrEmpty(text)) continue;

                    if (!header) { sb.AppendLine().AppendLine("<b>Эффекты:</b>"); header = true; }
                    sb.AppendLine($"• {text}");
                }
            }

            var auras = enemy.GetComponentsInChildren<EnemyAuraEmitter>(includeInactive: false);
            if (auras != null && auras.Length > 0)
            {
                bool header = false;
                foreach (var aura in auras)
                {
                    if (aura == null) continue;
                    string t = aura.GetDisplayText();
                    if (string.IsNullOrEmpty(t)) continue;

                    if (!header) { sb.AppendLine().AppendLine("<b>Ауры:</b>"); header = true; }
                    sb.AppendLine($"• {t}");
                }
            }

            return sb.ToString().TrimEnd();
        }

        private static bool IsEnemyAt(Vector2 world)
        {
            var hits = Physics2D.OverlapPointAll(world);
            foreach (var h in hits)
            {
                if (h == null) continue;
                var enemy = h.GetComponentInParent<EnemyRuntime>();
                if (enemy == null) continue;
                if (enemy.BodyCollider == h) return true;
            }

            return false;
        }

        private void PositionOnce(EnemyRuntime enemy)
        {
            if (_panelRect == null || _canvasRect == null || enemy == null) return;
            var cam = Camera.main;
            if (cam == null) return;

            Vector3 screenPos = cam.WorldToScreenPoint(enemy.transform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect, screenPos, _uiCamera, out Vector2 localPoint);
            Vector2 desired = localPoint + screenOffset;

            Vector2 canvasSize = _canvasRect.rect.size;
            Vector2 canvasPivot = _canvasRect.pivot;
            float minX = -canvasSize.x * canvasPivot.x + edgePadding;
            float maxX = canvasSize.x * (1f - canvasPivot.x) - edgePadding;
            float minY = -canvasSize.y * canvasPivot.y + edgePadding;
            float maxY = canvasSize.y * (1f - canvasPivot.y) - edgePadding;

            Vector2 panelSize = _panelRect.rect.size;
            Vector2 pivot = _panelRect.pivot;

            float px = Mathf.Clamp(desired.x,
                minX + panelSize.x * pivot.x,
                maxX - panelSize.x * (1f - pivot.x));
            float py = Mathf.Clamp(desired.y,
                minY + panelSize.y * pivot.y,
                maxY - panelSize.y * (1f - pivot.y));

            _panelRect.anchoredPosition = new Vector2(px, py);
        }
    }
}