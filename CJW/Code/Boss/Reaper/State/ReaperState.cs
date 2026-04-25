using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.FSM;
using Works.CJW.Code.Boss.Reaper;

public class ReaperState : BossState
{
    protected ReaperBoss _reaper;

    public ReaperState(BossEnemy boss) : base(boss)
    {
        _reaper = boss as ReaperBoss;
    }
}