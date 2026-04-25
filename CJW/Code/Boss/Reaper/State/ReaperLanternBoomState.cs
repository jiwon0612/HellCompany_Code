using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperLanternBoomState : ReaperAttackState
{
    private const float _stunTime = 0.5f;
    private const float _explosionDelay = 1;
    private const float _explosionTime = 4;

    public ReaperLanternBoomState(BossEnemy boss) : base(boss)
    {
    }

    protected override async void AttackMoveSet()
    {
        _reaper.IsLanternAttacking = true;

        Camera mainCam = Camera.main;

        Vector2 targetPos = _target.transform.position;
        Vector2 viewPoint = mainCam.WorldToViewportPoint(targetPos);

        Vector2 lanternPos = Vector2.zero;

        if (viewPoint.x > 0.5f)
            lanternPos = mainCam.ViewportToWorldPoint(new Vector2(0.75f, 0.5f));
        else
            lanternPos = mainCam.ViewportToWorldPoint(new Vector2(0.25f, 0.5f));

        _reaper.LanternBombAttack(lanternPos, _explosionDelay, 8, _explosionTime,
            () => { _reaper.IsLanternAttacking = false; });

        int random = Random.Range(0, 1);

        if (random == 0)
        {
            _reaper.StunTime = _stunTime;
            base.AttackMoveSet();
        }
        else
            _reaper.ChangeState(ReaperStateType.Idle);
    }
}