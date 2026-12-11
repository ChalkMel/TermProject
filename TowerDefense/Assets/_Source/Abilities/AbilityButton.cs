using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Abilities
{
    public class AbilityButton : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI cooldownLabel;
        [SerializeField] private Image cooldownOverlay;

        private AbilityController _controller;
        private AbilityConfig _config;

        public AbilityType Type => _config != null ? _config.Type : default;

        private void Update()
        {
            if (_controller == null || _config == null) return;

            bool canUse = _controller.CanActivate(_config.Type);
            if (button != null) button.interactable = canUse;

            if (cooldownOverlay != null)
            {
                float remaining = _controller.CooldownRemaining(_config.Type);
                cooldownOverlay.fillAmount = _config.Cooldown > 0f ? remaining / _config.Cooldown : 0f;
            }

            if (cooldownLabel != null)
            {
                cooldownLabel.text = _controller.IsOnCooldown(_config.Type)
                    ? $"{_controller.CooldownRemaining(_config.Type):0.0}"
                    : string.Empty;
            }
        }
        
        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick() => _controller?.TryActivate(_config.Type);
        
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_config == null) return;
            AbilityTooltip.Instance?.Show(_config, (RectTransform)transform);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            AbilityTooltip.Instance?.Hide();
        }
        
        public void Init(AbilityController controller, AbilityConfig config)
        {
            _controller = controller;
            _config = config;

            if (button != null) button.onClick.AddListener(HandleClick);

            if (icon != null)
            {
                icon.sprite  = config.Icon;
                icon.enabled = config.Icon != null;
            }
        }
    }
}