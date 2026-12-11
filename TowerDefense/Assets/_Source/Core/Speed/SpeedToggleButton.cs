using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Speed
{
    public class SpeedToggleButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private string format = "{0}x";

        private string _lastText;
        
        private void Awake()
        {
            if (button == null) button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(OnClicked);
        }
        
        private void OnEnable()
        {
            if (GameSpeed.Instance != null) GameSpeed.Instance.SpeedChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (GameSpeed.Instance != null) GameSpeed.Instance.SpeedChanged -= Refresh;
        }
        
        private void OnClicked()
        {
            GameSpeed.Instance?.Cycle();
        }

        private void Refresh()
        {
            if (label == null) return;
            var gs = GameSpeed.Instance;
            if (gs == null) return;

            float speed = gs.IsPaused ? 0f : gs.UserSpeed;
            string text = string.Format(format, speed.ToString("0.#"));
            if (text == _lastText) return;
            _lastText = text;
            label.text = text;
        }
    }
}