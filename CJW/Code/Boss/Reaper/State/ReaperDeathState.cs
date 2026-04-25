using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Characters;

public class ReaperDeathState : ReaperState
{
    private readonly int _idleHash;
    private readonly int _deathHash;
    
    private CharacterAnimator _animator;
    private AnimationTrigger _trigger;
    
    public ReaperDeathState(BossEnemy boss) : base(boss) 
    {
        _animator = boss.GetCompo<CharacterAnimator>();
        _trigger = boss.GetCompo<AnimationTrigger>();
        _idleHash = Animator.StringToHash("Idle");
        _deathHash = Animator.StringToHash("Death");
    }

    public override void Enter()
    {
        base.Enter();

        _trigger.OnEndTrigger += HandleEndTrigger;
        
        _animator.SetParam(_idleHash, false);
        _animator.SetParam(_deathHash, true);
    }

    public override void Exit()
    {
        _trigger.OnEndTrigger -= HandleEndTrigger;
        base.Exit();
    }

    private void HandleEndTrigger()
    {
        
    }
}