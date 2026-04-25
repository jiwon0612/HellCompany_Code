using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperLightningAttackState : ReaperAttackState
{
    private const int _hitCount = 10;
    private const float _attackDelay = .25f;
    private const float _stunTime = 2f;

    public ReaperLightningAttackState(BossEnemy boss) : base(boss)
    {
    }

    protected override async void AttackMoveSet()
    {
        int randomValue = Random.Range(0, 1);
        if (randomValue == 0)
        {
            _reaper.StunTime = _stunTime;
            base.AttackMoveSet();
        }
        else
            _reaper.ChangeState(ReaperStateType.Idle);

        for (int i = 0; i < _hitCount; i++)
        {
            _reaper.LightningAttack(_target.transform.position);
            await Awaitable.WaitForSecondsAsync(_attackDelay);
        }
    }
}