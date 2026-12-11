using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LevelSystem.UI
{
    public class LevelCardButton : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private GameObject lockBadge;
        [SerializeField] private GameObject completedBadge;

        private Button _button;
        private bool _selected;
        private bool _locked;
        private LevelConfig _config;

        public LevelConfig Config => _config;
        public bool IsLocked => _locked;
        public event Action<LevelConfig> Clicked;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(HandleClick);
        }

        public void Bind(LevelCardViewModel vm)
        {
            _config = vm.Config;
            _locked = vm.Locked;

            if (titleText != null)    titleText.text    = vm.Title;
            if (subtitleText != null) subtitleText.text = vm.Subtitle;

            if (icon != null)
            {
                icon.sprite  = vm.Icon;
                icon.enabled = true;
            }

            if (lockBadge != null)      lockBadge.SetActive(vm.Locked);
            if (completedBadge != null) completedBadge.SetActive(!vm.Locked && vm.Completed);

            _button.interactable = !vm.Locked;
            

            _selected = false;
        }

        public void SetSelected(bool selected)
        {
            if (_locked) return;
            _selected = selected;
        }

        private void HandleClick()
        {
            if (_locked) return;
            Clicked?.Invoke(_config);
        }
    }
}