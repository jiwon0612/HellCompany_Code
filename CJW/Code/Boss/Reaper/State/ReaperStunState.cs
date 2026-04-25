using GondrLib.Events;
using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.FSM;
using Works.CJW.Code.Boss.Reaper;
using Works.CJW.Code.Combat;

public class ReaperStunState : ReaperState
{
    public ReaperStunState(BossEnemy boss) : base(boss)
    {
    }

    private float _stunTime;
    private float _timer;

    public override void Enter()
    {
        base.Enter();

        _timer = 0;
        _stunTime = _reaper.StunTime;
        Bus<BossStunStartEvent>.Raise(CombatEvents.BossStunStart);
    }

    public override void Update()
    {
        base.Update();
        _timer += Time.deltaTime;
        if (_timer >= _reaper.StunTime)
        {
            _timer = 0;
            _reaper.ChangeState(ReaperStateType.Idle);
        }
    }

    public override void Exit()
    {
        Bus<BossStunEndEvent>.Raise(CombatEvents.BossStunEnd);
        base.Exit();
    }
}