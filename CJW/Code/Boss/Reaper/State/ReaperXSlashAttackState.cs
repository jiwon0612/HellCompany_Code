using UnityEngine;
using Works.CJW.Code.Boss;

public class ReaperXSlashAttackState : ReaperAttackState
{
    private const float _attackDelay = .5f;
    private const float _attackSize = 5;
    private const float _attackTime = .25f;
    private const float _attackPreViewTime = .75f;
    private const int _attackDamage = 1;
    private const float _stunTime = 3f;

    public ReaperXSlashAttackState(BossEnemy boss) : base(boss)
    {
    }

    protected override async void AttackMoveSet()
    {
        for (int i = 0; i < 4; i++)
        {
            Vector2 dir = Random.insideUnitCircle;
            Vector2 startPos = _target.transform.position + (Vector3)(dir * _attackSize);
            Vector2 endPos = _target.transform.position + (Vector3)(-dir * _attackSize);
            _reaper.StraightAttackScythe(startPos, endPos, _attackTime, _attackPreViewTime, _attackDamage);
            await Awaitable.WaitForSecondsAsync(_attackDelay);
        }

        _reaper.StunTime = _stunTime;
        base.AttackMoveSet();
    }
}