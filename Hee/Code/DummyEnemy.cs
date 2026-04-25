using System.Collections;
using UnityEngine;
using Works.Hee.Code;

public class DummyEnemy : BaseEnemy
{
    [SerializeField] GameObject attackEffect;
    [SerializeField] LayerMask attackRange;
    [SerializeField] LayerMask GroundLayer;
    [SerializeField] float dashSpeed;
    [SerializeField] float dashDuration;
    [SerializeField] private int damage;
    [SerializeField] private float knockbackPower = 7f;
    [SerializeField] private GameObject GroundParticle;
  
    
  

    void OnTriggerStay2D(Collider2D collision)
    {

        if (!isInvincible && collision.CompareTag("Attack"))
            StartCoroutine(TakeDamage(Player.instance.attackDamage, attackEffect));
    }

    protected override void Move()
    {
     
    }

    protected override void Attack()
    {
    
    }
}