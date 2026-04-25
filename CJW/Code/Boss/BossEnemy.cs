using Unity.Cinemachine;
using UnityEngine;
using Works.Hee.Code;

namespace Works.CJW.Code.Boss
{
    public class BossEnemy : Character
    {
        public GameObject attackParticle;
        public CinemachineImpulseSource impulseSource;
        public float StunTime { get; set; }

        protected override void Awake()
        {
            base.Awake();
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!isInvincible && other.gameObject.CompareTag("Attack"))
            {
                TakeDamage(Player.instance.attackDamage, attackParticle);
            }
        }
        private async void TakeDamage(int damage, GameObject hitEffect)
        {
            if (isInvincible) return;

            isInvincible = true;
            SoundManager.Instance.Play("SLASH");
            hp -= damage;
            if (hitEffect)
            {
                GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
                effect.transform.localScale *= 2;
            }
                

            ScreenEffectManager.instance.CameraShake(impulseSource, 2f);
            if (hp <= 0)
            {
                Die();
                return;
            }
            await Awaitable.WaitForSecondsAsync(invincibleTime);
            isInvincible = false;
        }

        protected virtual void Die()
        {
        }
    } 
}