using System.Text;
using Core.Effects;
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
            
            if (nameText != null) nameText.text = _current.DisplayName;
            
            if (statsText == null) return;
            var sb = new StringBuilder(256); 
            sb.AppendLine($"ОЗ: {Mathf.CeilToInt(_current.CurrentHealth)} / {Mathf.CeilToInt(_current.MaxHealth)}"); 
            sb.AppendLine($"Урон: {_current.Damage:F1}"); 
            sb.AppendLine($"Скорость: {_current.Speed:F1}"); 
            sb.Append($"Награда: {_current.Reward}");
            
            AppendAuraEmitters(sb, _current); 
            AppendAppliedEffects(sb, _current);
            
            statsText.text = sb.ToString();
        }
        private static void AppendAuraEmitters(StringBuilder sb, EnemyRuntime enemy) 
        { 
            var auras = enemy.GetComponentsInChildren<EnemyAuraEmitter>(includeInactive: false); 
            if (auras == null || auras.Length == 0) return; 
            var header = false; 
            foreach (var aura in auras)
            {
                if (aura == null) continue;
                string text = aura.GetDisplayText();
                if (string.IsNullOrEmpty(text)) continue;

                if (!header) { sb.AppendLine().AppendLine("<b>Ауры (эмитит):</b>"); header = true; }
                sb.AppendLine($"• {text}"); 
            }
        } 
        private static void AppendAppliedEffects(StringBuilder sb, EnemyRuntime enemy)
        {
            if (enemy.Status == null) return;

            bool stunned = enemy.Status.IsStunned;

    
            bool hasDescribable = false;
            foreach (var effect in enemy.Status.GetActiveEffects())
            {
                if (effect is IDescribableEffect d && !string.IsNullOrEmpty(d.GetDisplayText()))
                {
                    hasDescribable = true;
                    break;
                }
            }

            if (!stunned && !hasDescribable) return;

            sb.AppendLine().AppendLine("<b>Эффекты (наложены):</b>");

            if (stunned)
                sb.AppendLine($"• Стан: {enemy.Status.StunRemaining:F1}с");

            foreach (var effect in enemy.Status.GetActiveEffects())
            {
                if (effect is not IDescribableEffect d) continue;
                string text = d.GetDisplayText();
                if (string.IsNullOrEmpty(text)) continue;
                sb.AppendLine($"• {text}");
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