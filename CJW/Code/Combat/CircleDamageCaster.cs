using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class CircleDamageCaster : MonoBehaviour
    {
        [SerializeField] private DamageCasterTrigger _trigger;
        private float _lifeTime;
        private float _timer;

        private bool _isInit;

        public void InitCircleCaster(Vector2 centerPos, float radius,float lifeTime,int damage)
        {
            transform.position = centerPos;
            transform.localScale = new Vector3(radius, radius, 1);
            
            _lifeTime = lifeTime;
            _timer = 0;

            _isInit = true;
            _trigger.InitTrigger(damage);
        }

        private void Update()
        {
            if (_isInit)
            {
                _timer += Time.deltaTime;
                if (_timer >= _lifeTime)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}