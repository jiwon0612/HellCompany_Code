using UnityEngine;

public class RangedEnemy : BaseEnemy
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] GameObject attackEffect;
    [SerializeField] float fireInterval;
    [SerializeField] float projectileSpeed;

    float fireTimer;

    protected override void Move()
    {
        rb.linearVelocity = Vector2.zero;
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Attack();
            fireTimer = fireInterval;
        }
    }

    protected override void Attack()
    {
        ChangeState(State.Attack);

        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Vector2 dir = ((Vector2)Player.instance.transform.position - (Vector2)transform.position).normalized;

        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        if (projRb)
            projRb.linearVelocity = dir * projectileSpeed;

        ChangeState(State.Chase);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (!isInvincible && collision.CompareTag("Attack"))
            StartCoroutine(TakeDamage(Player.instance.attackDamage, attackEffect));
    }
}