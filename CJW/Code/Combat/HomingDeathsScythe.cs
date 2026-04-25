using System;
using System.Collections;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class HomingDeathsScythe : MonoBehaviour
    {
        [SerializeField] private AnimationCurve animationCurve;

        private int _damage;
        private int _homingCount;
        private float _speed;
        private Transform _target;

        private Action _endCallback;
        
        private bool _isInit;

        public void HomingInit(Vector2 startPos, Transform target, float speed, int homingCount, int damage, Action callback = null)
        {
            transform.position = startPos;
            _target = target;
            _speed = speed;
            _homingCount = homingCount;
            _damage = damage;
            
            _isInit = true;
            _endCallback = callback;
            StartCoroutine(HomingCoroutine());
        }

        private IEnumerator HomingCoroutine()
        {
            for (int i = 0; i < _homingCount; i++)
            {
                float time = 0;
                Vector2 startPos = transform.position;
            
                Vector2 dir = _target.position - transform.position;
                float distance = Vector2.Distance(startPos, _target.position);
            
                Vector2 endPos = startPos + (dir.normalized * (distance* 1.5f));
                SoundManager.Instance.Play("THROW");
                //Vector2 endPos = _target.position;
                while (time < 1)
                {
                    time += Time.deltaTime / _speed;
                    transform.position = Vector2.Lerp(startPos, endPos, animationCurve.Evaluate(time));
                    yield return null;
                }
            }
            
            Destroy(gameObject);
            _endCallback?.Invoke();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isInit) return;

            if (other.gameObject.TryGetComponent(out Player player))
                player.Hit(_damage);
        }
    }
}