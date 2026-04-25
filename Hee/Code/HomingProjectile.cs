using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    [SerializeField] private int damage;
    [SerializeField] private float knockbackPower = 6f;

    private Rigidbody2D rb;
    private Transform target;
    private Vector2 dir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        target = Player.instance.transform;
        Destroy(gameObject, lifeTime);
    }

    private void Start()
    {
        dir = ((Vector2)target.position - rb.position).normalized;
    }

    void FixedUpdate()
    {
        if (!target)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = dir * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out var player))
        {
            if (Player.instance.isInvincible) return;

            Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                Debug.Log("DDDDDDDDDDDD");
                player.rb.AddForce(dir * knockbackPower, ForceMode2D.Impulse);
            }

            player.Hit(damage);
            Destroy(gameObject);
        }
    }
}