using System;
using System.Collections;
using UnityEngine;

namespace Core.Effects.Visuals
{
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledParticle : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;

        public GameObject Prefab { get; private set; }
        public event Action<PooledParticle> OnFinished;

        private Coroutine _returnRoutine;

        private void Awake()
        {
            if (particles == null) particles = GetComponent<ParticleSystem>();
        }

        public void SetPrefab(GameObject prefab) => Prefab = prefab;

        public void Play()
        {
            gameObject.SetActive(true);
            if (_returnRoutine != null) { StopCoroutine(_returnRoutine); _returnRoutine = null; }
            if (particles != null)
            {
                particles.Clear();
                particles.Play();
            }
        }

        public void StopAndReturn()
        {
            if (particles != null)
                particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            
            if (!gameObject.activeInHierarchy)
            {
                if (_returnRoutine != null) { StopCoroutine(_returnRoutine); _returnRoutine = null; }
                OnFinished?.Invoke(this);
                return;
            }

            if (_returnRoutine != null) StopCoroutine(_returnRoutine);
            _returnRoutine = StartCoroutine(ReturnWhenFinished());
        }

        private IEnumerator ReturnWhenFinished()
        {
            float elapsed = 0f;
            while (elapsed < 5f && particles != null && particles.IsAlive())
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            _returnRoutine = null;
            OnFinished?.Invoke(this);
        }

        private void OnDisable()
        {
            if (_returnRoutine != null)
            {
                StopCoroutine(_returnRoutine);
                _returnRoutine = null;
                OnFinished?.Invoke(this);
            }
            if (particles != null) particles.Clear();
        }
    }
}