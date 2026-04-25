using System;
using GondrLib.Events;
using UnityEngine;
using Works.CJW.Code.Boss.FSM;
using Works.CJW.Code.Combat;

namespace Works.CJW.Code.Boss.Reaper
{
    public enum ReaperStateType
    {
        Idle,
        Stun,
        Death,
        AttackSetting,
        XSlashAttack,
        ThrowScytheAttack,
        HomingAttack,
        LanternBoom,
        LightningAttack,
    }
    
    public class ReaperBoss : BossEnemy
    {
        [SerializeField] private DeathsScythe deathsScythePrefab;
        [SerializeField] private WarningAreaBox warningAreaPrefab;
        [SerializeField] private BoxDamageCaster boxCasterPrefab;
        [SerializeField] private HomingDeathsScythe homingScythePrefab;
        [SerializeField] private LanternBomb lanternBombPrefab;
        [SerializeField] private WarningAreaCircle warningCirclePrefab;
        [SerializeField] private Lightning lightningPrefab;

        public int BossPageCount { get; set; } = 1;
        public bool IsScytheAttacking { get; set; } = false;
        public bool IsLanternAttacking { get; set; } = false;

        public bool IsBossStage { get; private set; }
        
        private BossStateMachine<ReaperStateType> _stateMachine;
        
        protected override void InitCompo()
        {
            base.InitCompo();
            _stateMachine = new BossStateMachine<ReaperStateType>(this, "Reaper");
            Bus<MapRotateEvent>.onEvent += HandleMapRotateEvent;
        }

        private void OnDestroy()
        {
            Bus<MapRotateEvent>.onEvent -= HandleMapRotateEvent;
        }

        private void HandleMapRotateEvent(MapRotateEvent evt)
        {
            IsBossStage = evt.isBossStage;
        }

        private void Start()
        {
            _stateMachine.ChangeState(ReaperStateType.Idle);
        }

        private void Update()
        {
            _stateMachine.UpdateStateMachine();
        }

        public void ChangeState(ReaperStateType newState)
        {
            _stateMachine.ChangeState(newState);
        }
        
        public void StraightThrowScythe(Vector2 startPos, Vector2 endPos, float time, float delayTime)
        {
            WarningAreaBox area = Instantiate(warningAreaPrefab);
            area.DrawArea(startPos, endPos,1,delayTime, () =>
            {
                SoundManager.Instance.Play("THROW");
                DeathsScythe scythe = Instantiate(deathsScythePrefab);
                scythe.InitScythe(startPos, endPos, time);
            });
        }
        
        public void StraightAttackScythe(Vector2 startPos, Vector2 endPos, float time, float delayTime, int damage)
        {
            WarningAreaBox area = Instantiate(warningAreaPrefab);
            area.DrawArea(startPos, endPos,1,delayTime, () =>
            {
                //공격로직
                BoxDamageCaster caster = Instantiate(boxCasterPrefab);
                caster.InitBoxCaster(startPos, endPos, time,1,damage);
                SoundManager.Instance.Play("BOSSSWORD");
            });
        }

        public void HomingScytheAttack(Vector2 startPos, float speed,int homingCount, int damage, Action endCallBack = null)
        {
            HomingDeathsScythe scythe = Instantiate(homingScythePrefab);
            scythe.HomingInit(startPos,Player.instance.transform ,speed,homingCount,damage, endCallBack);
        }

        public void LanternBombAttack(Vector2 pos, float explosionDelay, float size, float lifeTime, Action endCallback = null)
        {
            LanternBomb bomb = Instantiate(lanternBombPrefab);
            bomb.Explosion(pos,explosionDelay,size,lifeTime, endCallback);
            WarningAreaCircle circle = Instantiate(warningCirclePrefab);
            circle.DrawCircle(pos,size,explosionDelay);
        }

        public void LightningAttack(Vector2 pos)
        {
            SoundManager.Instance.Play("LIGHTNING");
            Lightning lightning = Instantiate(lightningPrefab);
            lightning.transform.position = pos;
        }
        
        protected override void Die()
        {
            ScoreManager.instance.Evaluation();
            OnDeathEvent?.Invoke();
            Bus<BossDeathEvent>.Raise(CombatEvents.BossDeath);
            //FadeManager.instance.FadeSceneChange("StartScene",.75f);
            ChangeState(ReaperStateType.Death);
        }
    }
}