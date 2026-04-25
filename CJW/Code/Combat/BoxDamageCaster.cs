using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class BoxDamageCaster : MonoBehaviour
    {
        [SerializeField] private DamageCasterTrigger _trigger;
        private float _lifeTime;
        private float _timer;
        private bool _isInit;
        
        public void InitBoxCaster(Vector2 startPos, Vector2 endPos, float lifeTime, float size, int damage)
        {
            transform.position = startPos;
            transform.localScale = new Vector3(Vector2.Distance(startPos, endPos), size, 0);
            Vector2 dir =  endPos - startPos;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.eulerAngles = new Vector3(0, 0, angle);
            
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