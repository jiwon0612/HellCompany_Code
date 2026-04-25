using System.Collections;
using UnityEngine;
using Works.Hee.Code;

public class MeleeEnemy : BaseEnemy
{
    [SerializeField] GameObject attackEffect;
    [SerializeField] LayerMask attackRange;
    [SerializeField] LayerMask GroundLayer;
    [SerializeField] float dashSpeed;
    [SerializeField] float dashDuration;
    [SerializeField] private int damage;
    [SerializeField] private float knockbackPower = 7f;
    [SerializeField] private GameObject GroundParticle;
    bool isDashing;

    protected override void Move()
    {
        if (isDashing) return;

        Vector2 dir = ((Vector2)Player.instance.transform.position - rb.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }

    protected override void Attack()
    {
        if (!isDashing)
            StartCoroutine(Dash());
    }

    IEnumerator Dash()
    {
        isDashing = true;
        ChangeState(State.Attack);

        Vector2 dir = ((Vector2)Player.instance.transform.position - rb.position).normalized;
        rb.linearVelocity = dir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;
        isDashing = false;
        ChangeState(State.Chase);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & attackRange.value) != 0)
            Attack();

        if (collision.TryGetComponent<Player>(out var player))
        {
            if (Player.instance.isInvincible) return;

            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                Debug.Log(collision.gameObject.name);
                Vector2 dir = ((Vector2)player.transform.position - rb.position).normalized;
                playerRb.AddForce(dir * knockbackPower, ForceMode2D.Impulse);
            }
            player.Hit(damage);
            Destroy(gameObject);
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Debug.Log("Ground");
            Instantiate(GroundParticle, transform.position + new Vector3(0, 0.5f, 0), Quaternion.Euler(-124.949f, 0, 0));
            Destroy(gameObject);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {

        if (!isInvincible && collision.CompareTag("Attack"))
        {
            Debug.Log(attackEffect.name);
            StartCoroutine(TakeDamage(Player.instance.attackDamage, attackEffect));
        }
    }
}