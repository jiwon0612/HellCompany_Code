using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using Works.Hee.Code;

public abstract class BaseEnemy : Character
{
    [SerializeField] protected int prize;
    [SerializeField] protected float knockbackForce;
    [SerializeField] protected float loseTargetDistance;

    public GameObject dieParticle;

    private CinemachineImpulseSource impulseSource;
    public bool isDisabled = false;
    public int SpawnIndex;
    protected Rigidbody2D rb;
    protected State currentState;

    protected bool isDetect;
    protected bool isTarget;


    public void SetDisabled(bool disabled)
    {
        isDisabled = disabled;
    }
    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        ChangeState(State.Idle);
        
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    protected virtual void Update()
    {
        float dist = Vector2.Distance(transform.position, Player.instance.transform.position);

        if (currentState != State.Death && dist > loseTargetDistance)
        {
            isDetect = false;
            ChangeState(State.Idle);
        }

        if (currentState == State.Idle && isDetect)
            ChangeState(State.Chase);
    }

    protected virtual void FixedUpdate()
    {
        if (currentState == State.Chase)
            Move();
    }

    protected abstract void Move();
    protected abstract void Attack();

    public void OnDetect()
    {
        isDetect = true;
    }

    protected IEnumerator TakeDamage(int damage, GameObject hitEffect)
    {
        isInvincible = true;
        SoundManager.Instance.Play("SLASH");
        hp -= damage;
        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));

        
        rb.linearVelocity = Vector2.zero;
        Vector2 knockDir = (transform.position - Player.instance.transform.position + Vector3.up * 1.5f).normalized;
        rb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);
        ScreenEffectManager.instance.CameraShake(impulseSource, 2f);
        if (hp <= 0)
        {
            Die();
            yield break;
        }
        yield return new WaitForSecondsRealtime(invincibleTime-0.1f);
        isInvincible = false;
    }

    protected virtual void Die()
    {
        //PensionManager.instance.AddPension(isTarget ? prize : prize * -3);
        Instantiate(dieParticle, transform.position, transform.rotation);
        ChangeState(State.Death);
        if (isDisabled)
        {
            CurrencyUIManager.instance.RemoveSoul(1);
            ScoreManager.instance.AddMissScore(300);
        }
        else
        {
            CurrencyUIManager.instance.AddSoul(1);
            if (ScoreManager.instance != null)
                ScoreManager.instance.AddKillScore(100);
        }
        Destroy(gameObject);
    }

    protected void ChangeState(State next)
    {
        if (currentState == next)
            return;

        currentState = next;
    }
}


public enum State
{
    Idle,
    Chase,
    Attack,
    Death
}
