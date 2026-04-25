using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperAttackState : ReaperState
{
    protected Player _target;

    public ReaperAttackState(BossEnemy boss) : base(boss)
    {
    }

    public override void Enter()
    {
        base.Enter();
        _target = Player.instance;

        AttackMoveSet();
    }

    protected virtual async void AttackMoveSet()
    {
        _reaper.ChangeState(ReaperStateType.Stun);
    }
}