using System;
using System.Collections;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class LanternBomb : MonoBehaviour
    {
        [SerializeField] private Transform effectObject;
        [SerializeField] private int damage;

        private CircleCollider2D _collider;
        private Action _endCallback;
        
        private float _lifeTime;
        private float _timer;
        private bool _isExplosion;
        
        public void Explosion(Vector2 position, float explosionDelay,float size, float lifeTime, Action callback = null)
        {
            transform.position = position;
            _collider = GetComponent<CircleCollider2D>();
            _lifeTime = lifeTime;
            _timer = 0;
            _isExplosion = false;

            _collider.radius = size;
            effectObject.localScale = new Vector3(size, size, 1);
            _endCallback = callback;
            effectObject.gameObject.SetActive(false);
            
            StartCoroutine(ExplosionDelayCoroutine(explosionDelay));
        }

        private void Update()
        {
            if (!_isExplosion) return;
            
            _timer += Time.deltaTime;
            if (_timer >= _lifeTime)
            {
                _endCallback?.Invoke();
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isExplosion) return;
            
            if (other.gameObject.TryGetComponent(out Player player))
            {
                player.Hit(damage);
            }
        }

        private IEnumerator ExplosionDelayCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            SoundManager.Instance.Play("FIRE");
            _isExplosion = true;
            effectObject.gameObject.SetActive(true);
        }
    }
}