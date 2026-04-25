using System;
using GondrLib.Events;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class DeathsScythe : MonoBehaviour
    {
        [SerializeField] private int damage;
        [SerializeField] private AnimationCurve speedCurve;
        [SerializeField] private DamageCasterTrigger trigger;
        
        private float _speed;
        private float _timer;

        private Vector2 _startPosition;
        private Vector2 _endPosition;

        private bool _isInit;
        
        public void InitScythe(Vector2 startPos, Vector2 endPos, float time)
        {
            transform.position = startPos;
            
            _startPosition = startPos;
            _endPosition = endPos;
            _isInit = true;
            _speed = time;
            _timer = 0;
            
            Bus<SpawnScytheEvent>.Raise(CombatEvents.SpawnScythe);
        }

        private void Update()
        {
            if (_isInit)
            {
                if (_timer >= 1)
                {
                    DestroyProjectile();
                }
                _timer += Time.deltaTime / _speed;
                
                transform.position = Vector2.Lerp(_startPosition, _endPosition, speedCurve.Evaluate(_timer));
            }
        }
        
        private void DestroyProjectile()
        {
            Destroy(gameObject);
            Bus<DestroyScytheEvent>.Raise(CombatEvents.DestroyScythe);
        }
    }
}