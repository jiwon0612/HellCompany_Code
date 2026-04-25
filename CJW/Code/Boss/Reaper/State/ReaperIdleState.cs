using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.FSM;
using Works.CJW.Code.Boss.Reaper;

public class ReaperIdleState : ReaperState
{
    public ReaperIdleState(BossEnemy boss) : base(boss)
    {
    }

    private float _waitTime;
    private float _timer;

    public override void Enter()
    {
        base.Enter();
        _waitTime = Random.Range(0.4f, 0.7f);
        _timer = 0;
        
    }

    public override void Update()
    {
        base.Update();
        _timer += Time.deltaTime;
        if (_timer >= _waitTime)
        {
            _timer = 0;
            _reaper.ChangeState(ReaperStateType.AttackSetting);
        }
    }
}