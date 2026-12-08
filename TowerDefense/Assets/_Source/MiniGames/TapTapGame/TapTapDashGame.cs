using System;
using MiniGames.TapTapDash;
using TMPro;
using UnityEngine;

namespace MiniGames.TapTapGame
{
    public class TapTapDashGame : MonoBehaviour
    {
        [SerializeField] private TapTapDashRunner runner;

        [Header("UI — Lose")]
        [SerializeField] private GameObject gameOverPanel;
        
        [Header("UI — Win")]
        [SerializeField] private GameObject winPanel;

        [Header("Restart")]
        [SerializeField] private string restartSceneName = "";

        private bool _ended;
        public event Action<bool> OnGameEnded;
        private bool _restartEnabled = true;

        private void Awake()
        {
            runner.OnFell         += HandleFell;
            runner.OnFinished     += HandleFinished;

            gameOverPanel.SetActive(false);
            winPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            runner.OnFell         -= HandleFell;
            runner.OnFinished     -= HandleFinished;
        }
        

        private void HandleFell()
        {
            if (_ended) return;
            _ended = true;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            OnGameEnded?.Invoke(false);
        }

        private void HandleFinished()
        {
            if (_ended) return;
            _ended = true;
            if (winPanel != null) winPanel.SetActive(true);
            OnGameEnded?.Invoke(true);
        }
    }
}