using System;
using UnityEngine;
using UnityEngine.Events;

namespace Works.CJW.Code.Combat
{
    public class LightningTrigger : MonoBehaviour
    {
        public UnityEvent OnEndTrigger;
        public UnityEvent OnAttackTrigger;
        
        public void OnAnimationEnd() => OnEndTrigger?.Invoke();
        public void OnAttack() => OnAttackTrigger?.Invoke();
    }
}