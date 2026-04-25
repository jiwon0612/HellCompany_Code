namespace Works.CJW.Code.Boss.FSM
{
    public class BossState
    {
        protected BossEnemy _boss;

        public BossState(BossEnemy boss)
        {
            _boss = boss;
        }

        public virtual void Enter()
        {}
        public virtual void Update()
        {}
        public virtual void Exit()
        {}
    }
}