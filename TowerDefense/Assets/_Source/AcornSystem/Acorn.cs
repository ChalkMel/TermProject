using System;
using Core.Input;
using DG.Tweening;
using Resources;
using Pool;
using SoundSystem;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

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
        private Tween _returnTween;

        public event Action<Acorn> OnPickedUp;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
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
            _returnTween?.Kill();
            _returnTween = null;
            transform.DOKill();
            transform.localScale = Vector3.one;

            if (_collider != null) _collider.enabled = false;
            gameObject.SetActive(false);
        }

       
        private void Update()
        {
            if (_picked) return;
            if (InputReader.Instance == null) return;
            if (!InputReader.Instance.ClickDown) return;
            if (InputReader.Instance.IsPointerOverUI()) return;

            var cam = Camera.main;
            if (cam == null) return;

            Vector2 mouseWorld = cam.ScreenToWorldPoint(InputReader.Instance.Point);
            if (_collider.OverlapPoint(mouseWorld))
                PickUp();
        }

        public void PickUp()
        {
            if (_picked) return;
            _picked = true;

            _audio?.Play(SoundType.AcornPickup);
            _credits?.AddMoney(_reward);
            OnPickedUp?.Invoke(this);

            Puncher.Punch(transform);
            
            _returnTween?.Kill();
            _returnTween = DOVirtual.DelayedCall(0.3f, () =>
            {
                _returnTween = null;
                _returnCallback?.Invoke();
            });
        }
    }
}