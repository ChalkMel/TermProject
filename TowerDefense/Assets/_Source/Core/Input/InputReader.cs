using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public enum GameplayMode { None, Game, Minigame }

    public class InputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputAsset;
        [SerializeField] private bool dontDestroyOnLoad = true;

        public static InputReader Instance { get; private set; }

        private InputActionMap _gameplayMap;
        private InputActionMap _minigameMap;

        private InputAction _point;
        private InputAction _click;
        private InputAction _cancel;
        private InputAction _move;
        private InputAction _tap;

        public Vector2 Point => _point?.ReadValue<Vector2>() ?? Vector2.zero;
        public Vector2 Move  => _move?.ReadValue<Vector2>() ?? Vector2.zero;
        public bool ClickDown  => _click  != null && _click.WasPressedThisFrame();
        public bool ClickHeld  => _click  != null && _click.IsPressed();
        public bool CancelDown => _cancel != null && _cancel.WasPressedThisFrame();
        public bool TapDown    => _tap    != null && _tap.WasPressedThisFrame();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);

            _gameplayMap = inputAsset.FindActionMap("Gameplay", true);
            _minigameMap = inputAsset.FindActionMap("Minigame", true);

            _point  = _gameplayMap.FindAction("Point",  true);
            _click  = _gameplayMap.FindAction("Click",  true);
            _cancel = _gameplayMap.FindAction("Cancel", true);
            _move   = _gameplayMap.FindAction("Move",   true);
            _tap    = _minigameMap.FindAction("Tap",    true);

            SetMode(GameplayMode.Game);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetMode(GameplayMode mode)
        {
            switch (mode)
            {
                case GameplayMode.Game:
                    _gameplayMap.Enable();
                    _minigameMap.Disable();
                    break;
                case GameplayMode.Minigame:
                    _gameplayMap.Disable();
                    _minigameMap.Enable();
                    break;
                case GameplayMode.None:
                    _gameplayMap.Disable();
                    _minigameMap.Disable();
                    break;
            }
        }

        public bool IsPointerOverUI()
        {
            var es = EventSystem.current;
            return es != null && es.IsPointerOverGameObject();
        }
    }
}