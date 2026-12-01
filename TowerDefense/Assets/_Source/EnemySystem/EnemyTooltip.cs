using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace EnemySystem
{
    public class EnemyTooltip : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Image healthFill;

        [Header("Positioning")]
        [SerializeField] private Vector2 screenOffset = new Vector2(0f, -120f);
        [SerializeField] private float edgePadding = 8f;

        private RectTransform _rect;
        private RectTransform _canvasRect;
        private Camera _uiCamera;

        private void Awake()
        {
            _rect = transform as RectTransform;

            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                _canvasRect = canvas.transform as RectTransform;
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    _uiCamera = canvas.worldCamera;
            }

            gameObject.SetActive(false);
        }

        public void Show(EnemyRuntime enemy, Vector2 screenPos)
        {
            if (enemy == null || enemy.Config == null) return;

            gameObject.SetActive(true);

            if (nameText != null)
                nameText.text = enemy.Config.name;

            if (statsText != null)
            {
                var status = enemy.Status;
                string slow = status != null && status.IsSlowed
                    ? $"\nSlowed: {(1f - status.MoveSpeedMultiplier) * 100f:F0}%"
                    : "";
                statsText.text =
                    $"HP: {enemy.CurrentHealth:F0}\n" +
                    $"Damage: {enemy.Config.Damage:F0}" +
                    slow;
            }

            if (healthFill != null)
                healthFill.fillAmount = enemy.Config.MaxHealth > 0
                    ? enemy.CurrentHealth / enemy.Config.MaxHealth
                    : 0f;

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
            TooltipPositioner.PlaceNearScreenPoint(
                _rect, _canvasRect, _uiCamera, screenPos, screenOffset, edgePadding);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            
        }
    }
}