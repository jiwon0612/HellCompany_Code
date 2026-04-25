using GondrLib.Events;

namespace Works.CJW.Code.Combat
{
    public static class CombatEvents
    {
        public static readonly DestroyScytheEvent DestroyScythe = new DestroyScytheEvent();
        public static readonly SpawnScytheEvent SpawnScythe = new SpawnScytheEvent();
        public static readonly BossStunStartEvent BossStunStart = new BossStunStartEvent();
        public static readonly BossStunEndEvent BossStunEnd = new BossStunEndEvent();
        public static readonly BossDeathEvent BossDeath = new BossDeathEvent();
    }

    public class DestroyScytheEvent : IEvent
    {
        
    }

    public class SpawnScytheEvent : IEvent
    { 
        
    }
    
    public class BossStunStartEvent : IEvent {}
    public class BossStunEndEvent : IEvent {} 
    
    public class BossDeathEvent : IEvent {}
}