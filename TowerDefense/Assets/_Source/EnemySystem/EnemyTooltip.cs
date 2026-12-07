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

        private RectTransform _panelRect;
        private RectTransform _canvasRect;
        private Canvas _canvas;
        private Camera _uiCamera;

        private EnemyRuntime _current;
        private float _lastHp = -1f;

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
            _current = enemy;
            _lastHp = -1f;
            if (panel != null) panel.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            _current = null;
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
            
            if(_current.gameObject.TryGetComponent( out EnemyStatAura emitter)){}
            if(_current.gameObject.TryGetComponent( out TowerStatDebuffAura emitter2)){}
            
            if (statsText != null)
                statsText.text =
                    $"ХП: {Mathf.CeilToInt(_current.CurrentHealth)} / {Mathf.CeilToInt(_current.MaxHealth)}\n" +
                    $"Урон: {_current.Damage:F1}\n" +
                    $"Скорость: {_current.Speed:F1}\n" +
                    $"Награда: {_current.Reward}\n";
            if(emitter != null)
                statsText.text += $"{emitter.Multiplier} on {emitter.TargetStat}";
            if(emitter2 != null)
                statsText.text += $"{emitter2.Multiplier} on {emitter2.TargetStat}";
            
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