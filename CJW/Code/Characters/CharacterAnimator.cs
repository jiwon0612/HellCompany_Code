using UnityEngine;

namespace Works.CJW.Code.Characters
{
    public class CharacterAnimator : MonoBehaviour, ICharacterCompo
    {
        private Animator _animator;
        
        public void Init(Character character)
        {
            _animator = character.GetComponentInChildren<Animator>();
        }
        
        public void SetParam(int hash, float value) => _animator.SetFloat(hash, value);
        public void SetParam(int hash, int value) => _animator.SetInteger(hash, value);
        public void SetParam(int hash, bool value) => _animator.SetBool(hash, value);
        public void SetParam(int hash) => _animator.SetTrigger(hash);
    }
}