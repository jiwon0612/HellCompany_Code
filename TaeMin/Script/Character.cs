using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using Works.CJW.Code.Characters;

public class Character : MonoBehaviour
{
    public UnityEvent<int> OnHitEvent;
    public UnityEvent OnDeathEvent;
    
    public Rigidbody2D rb { get; protected set; }

    protected Dictionary<Type, ICharacterCompo> _compos;


    [Header("HP")]
    public int maxHp;
    public int hp;

    [Header("Attack")]
    public int attackDamage;

    [Header("Move")]
    public int moveSpeed;

    [Header("Invincible")]
    public bool isInvincible;
    public float invincibleTime;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hp = maxHp;

        GetCompos();
        InitCompo();
    }

    protected virtual void GetCompos()
    {
        _compos = GetComponentsInChildren<ICharacterCompo>(true).ToList().ToDictionary(k => k.GetType(), v => v);
    }
    
    protected virtual void InitCompo()
    {
        _compos.ToList().ForEach(x => x.Value.Init(this));
    }

    protected IEnumerator HitStop(float time)
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(time);
        Time.timeScale = 1;
    }


    public T GetCompo<T>() where T : ICharacterCompo => (T)_compos.GetValueOrDefault(typeof(T));
}
