using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSystem
{
    public class HeatView : MonoBehaviour
    {
        [SerializeField] private HeatSystem heatSystem;
        [SerializeField] private Image fillBar;
        [SerializeField] private TextMeshProUGUI heatText;
        [SerializeField] private Button button;

        [Header("Wdtnf")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private Color coldColor;
        [SerializeField] private Color hotColor;
        [Range(0f, 1f)] [SerializeField] private float coldThreshold;
        [Range(0f, 1f)] [SerializeField] private float hotThreshold;
        [SerializeField] private bool smoothColor = true;
        [SerializeField] private float colorLerpSpeed;

        private Color _targetColor;
        private bool  _isOverheated;

        private void Awake()
        {
            _targetColor = normalColor;
            if (fillBar != null) fillBar.color = normalColor;

            if (heatSystem == null) return;

            heatSystem.OnHeatChanged        += Draw;
            heatSystem.OnOverheated         += HandleOverheat;
            heatSystem.OnOverheatRecovered  += HandleRecover;

            Draw(heatSystem.Heat, heatSystem.MaxHeat);

            if (button != null)
                button.onClick.AddListener(heatSystem.Press);
        }

        private void OnDestroy()
        {
            if (heatSystem == null) return;

            heatSystem.OnHeatChanged        -= Draw;
            heatSystem.OnOverheated         -= HandleOverheat;
            heatSystem.OnOverheatRecovered  -= HandleRecover;
        }

        private void Update()
        {
            if (!smoothColor || fillBar == null) return;
            if (fillBar.color == _targetColor && sr.color == _targetColor) return;

            fillBar.color = Color.Lerp(
                fillBar.color,
                _targetColor,
                colorLerpSpeed * Time.unscaledDeltaTime);
            sr.color = Color.Lerp(
                fillBar.color,
                _targetColor,
                colorLerpSpeed * Time.unscaledDeltaTime);
        }

        private void Draw(float heat, float max)
        {
            float normalized = max > 0f ? heat / max : 0f;

            if (fillBar != null)
            {
                fillBar.fillAmount = normalized;

                if (_isOverheated || normalized >= hotThreshold)
                    _targetColor = hotColor;
                else if (normalized <= coldThreshold)
                    _targetColor = coldColor;
                else
                    _targetColor = normalColor;

                if (!smoothColor)
                    fillBar.color = _targetColor;
            }

            if (heatText != null)
                heatText.text = $"{Mathf.RoundToInt(heat)} / {Mathf.RoundToInt(max)}";
        }

        private void HandleOverheat()
        {
            _isOverheated = true;
            _targetColor  = hotColor;
            if (!smoothColor && fillBar != null) fillBar.color = hotColor;
        }

        private void HandleRecover()
        {
            _isOverheated = false;
            
            if (heatSystem != null)
                Draw(heatSystem.Heat, heatSystem.MaxHeat);
        }
    }
}