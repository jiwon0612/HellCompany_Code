using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Works.CJW.Code.Input
{
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/Input/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Console.IPlayerActions
    {
        public Vector2 MovementKey { get; private set; }
        public Vector2 MouseScreenPosition { get; private set; }

        public event Action OnJumpPressed;
        public event Action OnChangePressed;
        public event Action<bool> OnAttackPressed;
        public event Action<bool> OnDashPressed;

        private Console _console;

        private void OnEnable()
        {
            if (_console == null)
            {
                _console = new Console();
                _console.Player.SetCallbacks(this);
            }

            _console.Player.Enable();
        }

        private void OnDisable()
        {
            _console.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementKey = context.ReadValue<Vector2>();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnJumpPressed?.Invoke();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnAttackPressed?.Invoke(true);
            else if (context.canceled)
                OnAttackPressed?.Invoke(false);
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnDashPressed?.Invoke(true);
            else if (context.canceled)
                OnDashPressed?.Invoke(false);
        }

        public void OnAim(InputAction.CallbackContext context)
        {
            MouseScreenPosition = context.ReadValue<Vector2>();
        }

        public void OnChange(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnChangePressed?.Invoke();
        }

        public Vector2 GetMousePosition()
        {
            Camera mainCam = Camera.main;
            Debug.Assert(mainCam != null, "MainCam is null");
            return mainCam.ScreenToWorldPoint(MouseScreenPosition);
        }
        
    }
}