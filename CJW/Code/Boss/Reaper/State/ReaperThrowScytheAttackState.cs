using System.Collections.Generic;
using UnityEngine;
using Works.CJW.Code.Boss;
using Works.CJW.Code.Boss.Reaper;

public class ReaperThrowScytheAttackState : ReaperAttackState
{
    private const float _offset = 2.5f;
    private const float _attackDelay = .25f;
    
    public ReaperThrowScytheAttackState(BossEnemy boss) : base(boss)
    {
    }

    protected override async void AttackMoveSet()
    {
        Camera mainCam = Camera.main;
        
        _reaper.IsScytheAttacking = true;
        
        if (Random.Range(0, 1) <= .5f)
        {
            _reaper.StunTime = 4f;
            base.AttackMoveSet();
        }
        else
        {
            _reaper.ChangeState(ReaperStateType.Idle);
        }
        
        for (int i = 0; i < 8; i++)
        {
            Vector2 passPoint = _target.transform.position;
            Vector2 direction = Random.insideUnitCircle;
            if (direction.sqrMagnitude < 0.0001f)
                direction = Vector2.right;
            
            Vector2 bl = mainCam.ViewportToWorldPoint(new Vector2(0, 0));
            Vector2 tr =  mainCam.ViewportToWorldPoint(new Vector2(1, 1));
            Vector2 tl = new Vector2(bl.x, tr.y);
            Vector2 br = new Vector2(tr.x, bl.y);

            List<Vector2> hits = new List<Vector2>();
            Vector2 dir = direction.normalized;
            
            if (IntersectLineSegment(passPoint, dir, bl, br - bl, out var h)) hits.Add(h);
            if (IntersectLineSegment(passPoint, dir, tl, tr - tl, out var h2)) hits.Add(h2);
            if (IntersectLineSegment(passPoint, dir, bl, tl - bl, out var h3)) hits.Add(h3);
            if (IntersectLineSegment(passPoint, dir, br, tr - br, out var h4)) hits.Add(h4);

            if (hits.Count < 2) continue;
            
            hits.Sort((a,b) =>
                Vector2.Dot(a- passPoint,dir).CompareTo(Vector2.Dot(b-passPoint,dir)));
            
            Vector2 startPos = hits[0];
            Vector2 endPos = hits[hits.Count - 1];
            
            startPos -= dir * _offset;
            endPos += dir * _offset;
            
            _reaper.StraightThrowScythe(startPos, endPos,1,0.5f);
            await Awaitable.WaitForSecondsAsync(_attackDelay);
        }

        _reaper.IsScytheAttacking = false;
    }
    
    private bool IntersectLineSegment(Vector2 p, Vector2 r, Vector2 q, Vector2 s, out Vector2 hit)
    {
        hit = Vector2.zero;

        float rxs = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(rxs) < 0.0001f)
            return false;

        Vector2 q_p = q - p;
        float t = (q_p.x * s.y - q_p.y * s.x) / rxs;
        float u = (q_p.x * r.y - q_p.y * r.x) / rxs;

        if (u >= 0f && u <= 1f)
        {
            hit = p + t * r;
            return true;
        }

        return false;
    }
}