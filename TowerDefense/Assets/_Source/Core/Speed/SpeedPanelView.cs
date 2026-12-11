using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Core.Speed
{
    public class SpeedPanelView : MonoBehaviour
    {
        [SerializeField] private Button[] speedButtons;
        [SerializeField] private TextMeshProUGUI[] speedLabels;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Color normalColor = new(0.15f, 0.15f, 0.15f, 1f);
        [SerializeField] private Color selectedColor = new(0.30f, 0.55f, 0.35f, 1f);

        private void Start()
        {
            if (speedButtons != null)
            {
                for (int i = 0; i < speedButtons.Length; i++)
                {
                    int idx = i;
                    speedButtons[i].onClick.AddListener(() => SelectSpeed(idx));
                }
            }

            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
            Refresh();
        }

        private void SelectSpeed(int idx)
        {
            var gs = GameSpeed.Instance;
            if (gs == null) return;

            if (gs.IsPaused) gs.PopPause();
            gs.SetUserSpeedByIndex(idx);
            Refresh();
        }

        private void TogglePause()
        {
            var gs = GameSpeed.Instance;
            if (gs == null) return;

            if (gs.IsPaused) gs.PopPause();
            else gs.PushPause();

            Refresh();
        }

        private void Refresh()
        {
            var gs = GameSpeed.Instance;
            if (gs == null) return;

            for (int i = 0; i < speedButtons.Length; i++)
            {
                if (speedButtons[i] == null) continue;
                var img = speedButtons[i].targetGraphic as Image;
                if (img != null)
                    img.color = (i == gs.CurrentIndex && !gs.IsPaused) ? selectedColor : normalColor;
            }

            if (pauseButton != null)
            {
                var img = pauseButton.targetGraphic as Image;
                if (img != null) img.color = gs.IsPaused ? selectedColor : normalColor;
            }
        }

        private void Update()
        {
            Refresh();
        }
    }
}