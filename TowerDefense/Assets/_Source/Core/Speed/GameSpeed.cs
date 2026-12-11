using UnityEngine;

namespace Core.Speed
{
    public class GameSpeed : MonoBehaviour
    {
        public static GameSpeed Instance { get; private set; }

        [SerializeField] private float[] speeds = { 1f, 2f, 3f, 5f, 0f };

        public float UserSpeed { get; private set; } = 1f;
        public bool IsPaused => _pauseRefCount > 0;
        public int CurrentIndex { get; private set; } = 0;
        public float[] Speeds => speeds;
        public event System.Action SpeedChanged;

        private int _pauseRefCount;
        private float _overrideSpeed = -1f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            UserSpeed = speeds.Length > 0 ? speeds[0] : 1f;
            CurrentIndex = 0;
            Apply();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetUserSpeed(float speed)
        {
            UserSpeed = Mathf.Max(0.01f, speed);
            for (int i = 0; i < speeds.Length; i++)
            {
                if (Mathf.Approximately(speeds[i], speed)) { CurrentIndex = i; break; }
            }
            Apply();
        }
        
        public void Cycle()
        {
            if (_pauseRefCount > 0 || _overrideSpeed >= 0f) return;

            if (speeds == null || speeds.Length == 0) return;

            int next = (CurrentIndex + 1) % speeds.Length;
            SetUserSpeedByIndex(next);
        }

        public void SetUserSpeedByIndex(int index)
        {
            if (speeds == null || speeds.Length == 0) return;
            index = Mathf.Clamp(index, 0, speeds.Length - 1);
            SetUserSpeed(speeds[index]);
        }

        public void PushPause()
        {
            _pauseRefCount++;
            Apply();
        }

        public void PopPause()
        {
            _pauseRefCount = Mathf.Max(0, _pauseRefCount - 1);
            Apply();
        }
        
        public void SetOverride(float speed)
        {
            _overrideSpeed = Mathf.Max(0f, speed);
            Apply();
        }

        public void ClearOverride()
        {
            _overrideSpeed = -1f;
            Apply();
        }

        private void Apply()
        {
            if (_pauseRefCount > 0)      Time.timeScale = 0f;
            else if (_overrideSpeed >= 0f) Time.timeScale = _overrideSpeed;
            else                         Time.timeScale = UserSpeed;

            SpeedChanged?.Invoke();
        }
    }
}