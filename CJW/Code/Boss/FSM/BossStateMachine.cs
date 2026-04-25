using System;
using System.Collections.Generic;
using UnityEngine;

namespace Works.CJW.Code.Boss.FSM
{
    public class BossStateMachine<T> where T : Enum
    {
        public BossState CurrentState { get; set; }
        private Dictionary<T, BossState> _states;

        public BossStateMachine(BossEnemy boss, string name)
        {
            _states = new Dictionary<T, BossState>();
            foreach (T type in Enum.GetValues(typeof(T)))
            {
                Type classType = Type.GetType($"{name}{type.ToString()}State");
                Debug.Assert(classType != null, $"Finding type is null : {name}{type.ToString()}State");
                BossState state = Activator.CreateInstance(classType, new object[] {boss}) as BossState;
                _states.Add(type, state);
            }
        }

        public void ChangeState(T newStateType, bool forced = false)
        {
            BossState newState = _states.GetValueOrDefault(newStateType);
            Debug.Assert(newState != null,  $"State not found: {newStateType}");

            if (!forced && CurrentState == newState)
                return;
            
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        public void UpdateStateMachine() => CurrentState?.Update();
    }
}