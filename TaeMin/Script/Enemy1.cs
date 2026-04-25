using System.Collections;
using UnityEngine;

public class Enemy1 : Character
{
    public GameObject attackEffect;
    public bool isTarget;
    public int prize;
    public float knockbackForce;
    

    protected override void Awake()
    {
        base.Awake();
    }
    IEnumerator GetDamage(int damage)
    {
        hp -= damage;
        Instantiate(this.attackEffect, transform.position, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
        if (hp <= 0) Die();

        rb.linearVelocity = Vector3.zero;
        rb.AddForce((transform.position - Player.instance.transform.position + new Vector3(0,1.5f)) * knockbackForce,ForceMode2D.Impulse);

        isInvincible = true;
        yield return new WaitForSecondsRealtime(invincibleTime);
        isInvincible = false;
    }
    
    private void Die()
    {
        

        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Attack") && !isInvincible)
        {
            StartCoroutine(GetDamage(Player.instance.attackDamage));
        }
    }
}
