using System;
using UnityEngine;
using EnemySystem;
using Pool;
using SoundSystem;

namespace TowersSystem.Runtimes
{
  public class Projectile : MonoBehaviour, IPoolableItem
  {
    [SerializeField] private float hitDistance = 0.15f;
    [SerializeField] private float maxLifetime = 5f;
    [SerializeField] private float rotateToDirection = 0f;

    private EnemyRuntime _target;
    private IAudioService _audio;
    private float _damage;
    private float _speed;
    private AttackerTowerRuntime _tower;
    private float _stunDuration;
    private Action _returnCallback;

    public void SetCallback(System.Action callback) => _returnCallback = callback;
    public void Activate() => gameObject.SetActive(true);

    public void Initialize(EnemyRuntime target, float damage, float speed,
      AttackerTowerRuntime attacker, float stunDuration = 0f, IAudioService audio = null)
    {
      _target = target;
      _damage = damage;
      _speed = speed;
      _tower = attacker;
      _stunDuration = stunDuration;
      _audio = audio;
    }

    private void Update()
    {
      if (_target == null || !_target.IsAlive)
      {
         _target = _tower.FindClosestEnemy();
         if (_target == null)
         {
           _tower.UpdateCooldown();
           Destroy(gameObject);
           return;
         }
      }

      Vector2 current = transform.position;
      Vector2 goal = _target.transform.position;
      Vector2 direction = (goal - current).normalized;

      transform.position = current + direction * (_speed * Time.deltaTime);

      if (rotateToDirection != 0f)
      {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + rotateToDirection);
      }

      if (Vector2.Distance(transform.position, goal) <= hitDistance)
      {
        _target.TakeDamage(_damage);
        if (_stunDuration > 0f) 
          _target.Status.AddStun(_stunDuration);
        OnHitOrExpire();
      }
    }
    private void OnHitOrExpire() 
    {
      _returnCallback?.Invoke();
    }
    public void Deactivate()
    {
      StopAllCoroutines();
      CancelInvoke();
      _returnCallback = null;
      gameObject.SetActive(false);
    }
  }
}