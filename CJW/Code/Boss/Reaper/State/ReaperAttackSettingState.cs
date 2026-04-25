using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperAttackSettingState : ReaperState
{
    public ReaperAttackSettingState(BossEnemy boss) : base(boss)
    {
    }

    public override void Update()
    {
        base.Update();
        if (_reaper.IsBossStage)
        {
            Attack();
            return;
        }
    }

    private void Attack()
    {
        int randomValue = Random.Range(0, 3);

        //_reaper.ChangeState(ReaperStateType.XSlashAttack);
        //_reaper.ChangeState(ReaperStateType.HomingAttack);
        //_reaper.ChangeState(ReaperStateType.ThrowScytheAttack);
        //_reaper.ChangeState(ReaperStateType.LanternBoom);

        if (randomValue == 0) //복합 불가 패턴
        {
            RandomSingleAttack();
        }
        else if (randomValue == 1) // 낫 패턴
        {
            if (_reaper.IsScytheAttacking)
            {
                if(!_reaper.IsLanternAttacking)
                    RandomLanternAttack();
                else 
                    _reaper.ChangeState(ReaperStateType.Idle);
            }
            else
                RandomScytheAttack();
        }
        else if (randomValue == 2) // 랜턴 패턴
        {
            if (_reaper.IsLanternAttacking)
            {
                if (!_reaper.IsScytheAttacking)
                    RandomScytheAttack();
                else
                    _reaper.ChangeState(ReaperStateType.Idle);
            }
            else 
                RandomLanternAttack();
        }
    }

    private void RandomSingleAttack()
    {
        int randomValue = Random.Range(0, 2);
        if (randomValue == 0)
            _reaper.ChangeState(ReaperStateType.XSlashAttack);
        else if (randomValue == 1)
            _reaper.ChangeState(ReaperStateType.LightningAttack);
    }
    
    private void RandomScytheAttack()
    {
        int randomValue = Random.Range(0, 2);
        if (randomValue == 0)
            _reaper.ChangeState(ReaperStateType.ThrowScytheAttack);
        else if (randomValue == 1)
            _reaper.ChangeState(ReaperStateType.HomingAttack);
    }

    private void RandomLanternAttack()
    {
        _reaper.ChangeState(ReaperStateType.LanternBoom);
    }
}