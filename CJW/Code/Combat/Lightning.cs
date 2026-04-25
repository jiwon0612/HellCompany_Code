using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class Lightning : MonoBehaviour
    {
        [SerializeField] private int damage;
        [SerializeField] private CircleDamageCaster caster;

        private CircleCollider2D _collider;

        private void Awake()
        {
            _collider = GetComponent<CircleCollider2D>();
        }

        public void CastLightning()
        {
            caster.InitCircleCaster(transform.position,_collider.radius,10 ,damage);
        }
        
        public void DestroyGameObject()
        {
            Destroy(gameObject);
        }
    }
}