using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class DamageCasterTrigger : MonoBehaviour
    {
        private int _damage;
        private bool _isAttack;

        public void InitTrigger(int damage)
        {
            _damage = damage;
            _isAttack = false;
        }


        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out Player player) && !_isAttack)
            {
                player.Hit(_damage);
                _isAttack = true;
            }
        }
    }
}