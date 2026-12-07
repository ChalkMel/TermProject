using System;
using Resources;
using Pool;
using SoundSystem;
using UnityEngine;
using UnityEngine.EventSystems;   // ← добавить

namespace AcornSystem
{
    [RequireComponent(typeof(Collider2D))]
    public class Acorn : MonoBehaviour, IPoolableItem
    {
        private AcornSpawner _spawner;
        private Credits _credits;
        private int _reward;
        private bool _picked;
        private Collider2D _collider;
        private Action _returnCallback;
        private IAudioService _audio;

        public event Action<Acorn> OnPickedUp;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            Debug.Log(_collider);
            if (_collider != null) _collider.isTrigger = true;
        }

        public void Initialize(AcornSpawner spawner, Credits credits, int reward, IAudioService audio)
        {
            _spawner = spawner;
            _credits = credits;
            _reward  = reward;
            _audio   = audio;
        }

        public void SetCallback(Action callback) => _returnCallback = callback;

        public void Activate()
        {
            _picked = false;
            if (_collider != null) _collider.enabled = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            if (_collider != null) _collider.enabled = false;
            gameObject.SetActive(false);
        }

        // ── Клик ───────────────────────────────────────────────
        private void Update()
        {
            if (_picked) return;
            if (!Input.GetMouseButtonDown(0)) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            var cam = Camera.main;
            if (cam == null) return;

            Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);

            Debug.Log($"[Acorn] myPos={(Vector2)transform.position} mouse={mouseWorld} " +
                      $"bounds={_collider.bounds} " +
                      $"overlapSelf={_collider.OverlapPoint(mouseWorld)} " +
                      $"enabled={_collider.enabled} active={gameObject.activeInHierarchy}");

            if (_collider.OverlapPoint(mouseWorld))
                PickUp();
        }

        public void PickUp()
        {
            if (_picked) return;
            _picked = true;

            _audio?.Play(SoundType.AcornPickup);
            if (_credits != null) _credits.AddMoney(_reward);
            OnPickedUp?.Invoke(this);
            _returnCallback?.Invoke();
            Destroy(gameObject);
        }
    }
}