using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiniGames.WolfAndEggs
{
    public class WolfAndEggsGame : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private EggSpawner spawner;
        [SerializeField] private WolfController wolf;

        [Header("Rules")]
        [SerializeField] private int startingScore = 0;
        [SerializeField] private int startingHealth = 3;
        [SerializeField] private int maxHealth = 5;
        [SerializeField] private bool scoreCanGoNegative = false;

        [Tooltip("Цель по очкам. 0 или меньше — цель отключена, победа по завершении всех предметов.")]
        [SerializeField] private int targetScore = 10;

        [Header("UI — In-Game")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [Tooltip("Картинки здоровья. Порядок: 0 — первый хп. Длина должна быть >= maxHealth.")]
        [SerializeField] private Image[] healthIcons;
        [Tooltip("Спрайт для полного хп (если задан, применяется к активным иконкам).")]
        [SerializeField] private Sprite healthFullSprite;
        [Tooltip("Спрайт для пустого хп (если задан, применяется к неактивным иконкам).")]
        [SerializeField] private Sprite healthEmptySprite;
        [Tooltip("Если true — пустые иконки скрываются, а не заменяются на empty-спрайт.")]
        [SerializeField] private bool hideEmptyHealthIcons = true;

        [SerializeField] private TextMeshProUGUI targetText;

        [Header("UI — Lose")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOverText;

        [Header("UI — Win")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TextMeshProUGUI winText;

        [Header("Restart")]
        [SerializeField] private string restartSceneName = "";

        private int _score;
        private int _health;
        private bool _ended;
        public event Action<bool> OnGameEnded;

        private void Awake()
        {
            ApplySettings();
            _score  = startingScore;
            _health = Mathf.Clamp(startingHealth, 0, maxHealth);
            _ended  = false;


            if (spawner != null)
            {
                spawner.OnItemCaught        += HandleCaught;
                spawner.OnItemMissed        += HandleMissed;
                spawner.OnSequenceCompleted += HandleSequenceCompleted;
            }

            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (winPanel != null)      winPanel.SetActive(false);

            PrewarmHealthIcons();
            UpdateUI();
        }

        private void Start()
        {
            spawner?.StartSpawning();
        }

        private void OnDestroy()
        {
            if (spawner == null) return;
            spawner.OnItemCaught        -= HandleCaught;
            spawner.OnItemMissed        -= HandleMissed;
            spawner.OnSequenceCompleted -= HandleSequenceCompleted;
        }
        
        private void ApplySettings()
        {
            var s = MinigameContext.GetSettings<WolfAndEggsSettings>();
            if (s == null) return;

            startingScore  = s.StartingScore;
            startingHealth = s.StartingHealth;
            maxHealth      = s.MaxHealth;
            targetScore    = s.TargetScore;
        }
        
        private void PrewarmHealthIcons()
        {
            if (healthIcons == null) return;

            for (int i = 0; i < healthIcons.Length; i++)
            {
                if (healthIcons[i] == null) continue;

                bool withinMax = i < maxHealth;
                healthIcons[i].gameObject.SetActive(withinMax);
            }
        }

        private void HandleCaught(FallingItem item)
        {
            if (_ended || item == null) return;
            var cfg = item.Config;
            if (cfg == null) return;
            Apply(cfg.CatchScore, cfg.CatchHealthDelta);
        }

        private void HandleMissed(FallingItem item)
        {
            if (_ended || item == null) return;
            var cfg = item.Config;
            if (cfg == null) return;
            Apply(cfg.MissScore, cfg.MissHealthDelta);
        }

        private void Apply(int scoreDelta, int healthDelta)
        {
            _score += scoreDelta;
            if (!scoreCanGoNegative) _score = Mathf.Max(0, _score);

            _health = Mathf.Clamp(_health + healthDelta, 0, maxHealth);
            UpdateUI();

            if (_health <= 0) { Lose(); return; }

            if (targetScore > 0 && _score >= targetScore) Win();
        }

        private void HandleSequenceCompleted()
        {
            if (_ended) return;

            if (targetScore > 0)
            {
                if (_score >= targetScore) Win();
                else Lose();
            }
            else
            {
                if (_health > 0) Win();
            }
        }

        private void UpdateUI()
        {
            if (scoreText != null) scoreText.text = $"Очки: {_score}";
            UpdateHealthIcons();

            if (targetText != null)
                targetText.text = $"Нужно: {targetScore}";
        }

        private void UpdateHealthIcons()
        {
            if (healthIcons == null) return;

            for (int i = 0; i < healthIcons.Length; i++)
            {
                var icon = healthIcons[i];
                if (icon == null) continue;

                bool withinMax = i < maxHealth;
                bool filled    = i < _health;

                if (!withinMax)
                {
                    icon.gameObject.SetActive(false);
                    continue;
                }

                if (filled)
                {
                    icon.gameObject.SetActive(true);
                    if (healthFullSprite != null) icon.sprite = healthFullSprite;
                    icon.color = Color.white;
                }
                else
                {
                    if (hideEmptyHealthIcons)
                    {
                        icon.gameObject.SetActive(false);
                    }
                    else
                    {
                        icon.gameObject.SetActive(true);
                        if (healthEmptySprite != null) icon.sprite = healthEmptySprite;
                        icon.color = Color.white;
                    }
                }
            }
        }

        private void Lose()
        {
            if (_ended) return;
            _ended = true;

            wolf?.SetActive(false);
            spawner?.StopSpawning();

            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (gameOverText != null)
                gameOverText.text = $"Очки: {_score}\n";
            OnGameEnded?.Invoke(false);
        }

        private void Win()
        {
            if (_ended) return;
            _ended = true;

            wolf?.SetActive(false);
            spawner?.StopSpawning();

            if (winPanel != null) winPanel.SetActive(true);
            if (winText != null)
                winText.text = $"Победа!\nОчки: {_score}\n";
            OnGameEnded?.Invoke(true);
        }
    }
}