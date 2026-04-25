using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperHomingAttackState : ReaperAttackState
{
    private const int _damage = 1;
    private const int _homingCount = 4;
    private const float _speed = 1.25f;

    private const float _stunTime = 3f;

    public ReaperHomingAttackState(BossEnemy boss) : base(boss)
    {
    }

    public override void Enter()
    {
        _reaper.IsScytheAttacking = true;
        _reaper.HomingScytheAttack(Vector2.zero, _speed, _homingCount, _damage,
            () => { _reaper.IsScytheAttacking = false; });

        float randomValue = Random.Range(0, 1f);
        if (randomValue <= 0.5f)
            _reaper.ChangeState(ReaperStateType.Idle);
        else
        {
            _reaper.StunTime =  _stunTime;
            _reaper.ChangeState(ReaperStateType.Stun);
        }
    }
}