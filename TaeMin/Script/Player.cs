
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Works.CJW.Code.Input;
using Works.Hee.Code;

public class Player : Character
{
    public static Player instance;

    private Animator anim;
    public CapsuleCollider2D collider;
    private Afterimage afterimage;
    private Skill skill;

    public GameObject hitUi;

    public GameObject DieParticle;

    private bool isDie = false;
    private Vector3 v;

    [Header("Jump")]
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.7f;
    public LayerMask groundLayer;
    private bool isGrounded { get => Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); }

    [Header("Attack")]
    public GameObject attack;
    public Animator sickle;
    public float attackCoolTime;
    private bool isCanAttack = true;

    [Header("Dash")]
    public float dashDelay;
    public AnimationCurve dashCurve;
    public bool isDash;
    public float dashDistance = 10f;

    [Header("Tutorial")]
    public bool isAttackLock;
    public bool isDashLock;
    public bool isSkillLock;

    private CinemachineImpulseSource impulseSource;
    public PlayerInputSO playerInput;

    public UnityEvent<int> OnHealthChanged;

    PlayerState playerState;
    enum PlayerState
    {
        Idle,   // 0
        Run,   // 1
        Jump,   // 2
        Dash, //3
    }

    protected override void Awake()
    {
        if (instance == null) instance = this;

        anim = GetComponent<Animator>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        collider = GetComponent<CapsuleCollider2D>();
        afterimage = GetComponent<Afterimage>();
        skill = GetComponent<Skill>();
        base.Awake();

        playerInput.OnAttackPressed += HandleAttack;
        playerInput.OnDashPressed += HandleDash;
        playerInput.OnJumpPressed += Jump;
    }

    private void HandleAttack(bool value)
    {
        if (value)
            Attack();
    }
    private void HandleDash(bool value)
    {
        if (value)
            Dash();
    }

    private void Start()
    {
        attack.SetActive(false);
    }

    private void OnDestroy()
    {
        playerInput.OnAttackPressed -= HandleAttack;
        playerInput.OnDashPressed -= HandleDash;
        playerInput.OnJumpPressed -= Jump;
    }

    private void Update()
    {
        AnimUpdate();

        if (isDie)
        {
            transform.position = v;
        }
    }
    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        float moveInput = playerInput.MovementKey.x;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (!isDash)
        {
            if (moveInput > 0) transform.localScale = new Vector3(1.3f, 1.3f, 1);
            else if (moveInput < 0) transform.localScale = new Vector3(-1.3f, 1.3f, 1);
        }
    }

    void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void Attack()
    {
        if (isAttackLock) return;

        if (isCanAttack)
        {
            StartCoroutine(AttackCoroutine(attackCoolTime));
        }
    }

    IEnumerator AttackCoroutine(float coolTime)
    {
        Debug.Log("ATTACK");

        sickle.SetTrigger("Attack");
        SoundManager.Instance.Play("SWING");

        attack.SetActive(true);
        isCanAttack = false;
        yield return new WaitForSeconds(0.3f);
        attack.SetActive(false);
        yield return new WaitForSeconds(coolTime - 0.3f);
        isCanAttack = true;
    }

    void Dash()
    {
        if (isDashLock) return;

        if (!isDash)
        {
            Vector2 mouseWorldPos = playerInput.GetMousePosition();
            Vector2 dir = (mouseWorldPos - (Vector2)transform.position).normalized;
            Vector2 fixedTarget = (Vector2)transform.position + dir * dashDistance;
            SoundManager.Instance.Play("SWOOSH");
            StartCoroutine(DashCoroutine(fixedTarget));
        }
    }

    IEnumerator DashCoroutine(Vector2 targetPos)
    {
        StartCoroutine(InvincibleTime(0.5f));

        isDash = true;
        afterimage.makeafterimage=true;
        collider.isTrigger = true;
        ScreenEffectManager.instance.CameraShake(impulseSource, 0.2f);
        Vector2 startPos = transform.position;
        float t = 0f;
        float duration = 0.4f;
    
        rb.linearVelocity = Vector2.zero;

        if(targetPos.x > transform.position.x) transform.localScale = new Vector3(1.3f, 1.3f, 1);
        else transform.localScale = new Vector3(-1.3f, 1.3f, 1);

        while (t < 0.7f)
            {
                RaycastHit2D groundHit = Physics2D.Raycast(transform.position, Vector2.zero, 2f, groundLayer);
                if (groundHit) break;

                t += Time.deltaTime / duration;

                float curveT = dashCurve.Evaluate(t);

                transform.position = Vector2.Lerp(startPos, targetPos, curveT);

                yield return null;
            }

        rb.linearVelocity = Vector2.zero;
        afterimage.makeafterimage = false;
        collider.isTrigger = false;

        yield return new WaitForSecondsRealtime(dashDelay);
        isDash = false;
    }
    void AnimUpdate()
    {
        if (isDash)
        {
            playerState = PlayerState.Dash;
        }
        else
        {
            if (isGrounded)
            {
                if (playerInput.MovementKey.x != 0)
                {
                    playerState = PlayerState.Run;
                }
                else
                {
                    playerState = PlayerState.Idle;
                }
            }
            else
            {
                playerState = PlayerState.Jump;
            }
        }



        switch (playerState)
        {
            case PlayerState.Idle:
                anim.SetInteger("PlayerState", 0);
                break;
            case PlayerState.Run:
                anim.SetInteger("PlayerState", 1);
                break;
            case PlayerState.Jump:
                anim.SetInteger("PlayerState", 2);
                break;
            case PlayerState.Dash:
                anim.SetInteger("PlayerState", 3);
                break;
        }
    }

    void Die()
    {
        Debug.Log("게임오버");
        SoundManager.Instance.Play("DEATH");

        isDie = true;
        v = transform.position;

        if (DieParticle)
            Instantiate(DieParticle, transform.position, transform.rotation);

        Invoke("RestartScene", 2);
        
    }
    void RestartScene()
    {
        FadeManager.instance.FadeSceneChange("Hee", 1);
    }
    public void Hit(int damage)
    {
        if (isInvincible) return;
        
        if (skill.isShild)
        {
            
            skill.isShild = false;
            skill.shild.SetActive(false);

            ScreenEffectManager.instance.CameraShake(impulseSource, 2f);

            //StartCoroutine(HitStop(0.1f));

            StartCoroutine(InvincibleTime(invincibleTime));

            return;
        }
        if (ScoreManager.instance != null)
            ScoreManager.instance.AddHitScore(500);
        
        StartCoroutine(HitCoroutine(damage));
    }

    IEnumerator HitCoroutine(int damage)
    {
        if (isInvincible == false)
        {
            ScreenEffectManager.instance.CameraShake(impulseSource, 2f);
            
            //StartCoroutine(HitStop(0.1f));

            hp -= damage;
            OnHealthChanged.Invoke(hp);
            //Debug.Log("HIT, HP = " + hp);

            if (hp > 1)
            {
                hitUi.SetActive(true);
                yield return new WaitForSecondsRealtime(0.4f);
                hitUi.SetActive(false);
            }
            else
            {
                hitUi.SetActive(true);
            }

            if (hp <= 0f)
                Die();

            StartCoroutine( InvincibleTime(invincibleTime));
        }
        yield return null;
    }

    IEnumerator InvincibleTime(float time)
    {
        isInvincible = true;
        for (int i = 0; i < time*5; i++)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            gameObject.GetComponent<SpriteRenderer>().color = Color.gray;
            yield return new WaitForSecondsRealtime(0.1f);
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }
        isInvincible = false;
    }
}
