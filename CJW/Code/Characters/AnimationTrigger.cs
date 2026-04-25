using System;
using UnityEngine;

namespace Works.CJW.Code.Characters
{
    public class AnimationTrigger : MonoBehaviour, ICharacterCompo
    {
        public event Action OnEndTrigger;
        
        public void Init(Character character)
        {
            
        }

        public void AnimationEnd() => OnEndTrigger?.Invoke();
    }
}