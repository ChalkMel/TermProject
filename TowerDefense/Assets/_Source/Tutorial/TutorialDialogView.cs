using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tutorial
{
    public class TutorialDialogView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button continueButton;
        [SerializeField] private float typewriterSpeed = 50f;

        public event Action OnContinueRequested;
        public bool IsTyping { get; private set; }

        private Coroutine _typing;
        private string _fullText;

        private void Awake()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(RequestContinue);
            Hide();
        }

        public void Show(string message, bool showButton)
        {
            panel.SetActive(true);
            if (continueButton != null) continueButton.gameObject.SetActive(showButton);
            if (_typing != null) StopCoroutine(_typing);
            _fullText = message;
            _typing = StartCoroutine(Typewriter(message));
        }

        public void RequestContinue()
        {
            if (IsTyping)
            {
                if (_typing != null) StopCoroutine(_typing);
                messageText.text = _fullText;
                IsTyping = false;
                return;
            }
            OnContinueRequested?.Invoke();
        }

        public void Hide()
        {
            if (_typing != null) { StopCoroutine(_typing); _typing = null; }
            IsTyping = false;
            panel.SetActive(false);
        }

        private IEnumerator Typewriter(string text)
        {
            IsTyping = true;
            messageText.text = "";
            foreach (var ch in text)
            {
                messageText.text += ch;
                yield return new WaitForSecondsRealtime(1f / Mathf.Max(1f, typewriterSpeed));
            }
            IsTyping = false;
        }
    }
}