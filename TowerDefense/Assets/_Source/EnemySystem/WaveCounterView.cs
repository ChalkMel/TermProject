using TMPro;
using UnityEngine;

namespace EnemySystem
{
  public class WaveCounterView : MonoBehaviour
  {
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private TextMeshProUGUI waveIndexText;
    [SerializeField] private TextMeshProUGUI counterText;

    private void Awake()
    {
      if (spawner == null) return;

      spawner.OnWaveStarted += HandleWaveStarted;
      spawner.OnWaveCountersChanged += Draw;

      if (waveIndexText != null) waveIndexText.text = "";
      if (counterText != null) counterText.text = "";
    }

    private void OnDestroy()
    {
      if (spawner == null) return;

      spawner.OnWaveStarted -= HandleWaveStarted;
      spawner.OnWaveCountersChanged -= Draw;
    }

    private void HandleWaveStarted(int waveIndex)
    {
      if (waveIndexText != null)
        waveIndexText.text = $"Волна {waveIndex + 1}";
    }

    private void Draw(int killed, int total, int waveIndex)
    {
      if (counterText != null)
        counterText.text = $"Волна {waveIndex}: {killed} / {total}";
    }
  }
}