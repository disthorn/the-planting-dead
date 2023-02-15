using UnityEngine;
using UnityEngine.InputSystem;

namespace Brackeys9.Entity.Player.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }
        public int InputX { get; private set; }
        public int InputY { get; private set; }

        public bool JumpInput { get; private set; }

        public bool JumpInputStop { get; private set; }

        public bool InteractInput { get; private set; }

        private const float _jumpInputHoldTime = 0.07f;

        private float _jumpInputStartTime;

        private void Update()
        {
            CheckJumpInputHoldTime();
        }

        public void OnMoveInput(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();

            InputX = Mathf.RoundToInt(MoveInput.x);
            InputY = Mathf.RoundToInt(MoveInput.y);
        }

        public void OnInteractInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                InteractInput = true;

                Invoke(nameof(SetInteractInputFalse), 0.01f);
            }
        }

        public void OnJumpInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                JumpInput = true;
                JumpInputStop = false;
                _jumpInputStartTime = Time.time;
                Invoke(nameof(SetJumpInputFalse), 0.005f);
            }

            if (context.canceled)
            {
                JumpInputStop = true;
                Invoke(nameof(SetJumpInputStopFalse), 0.005f);
            }
        }

        public void SetJumpInputFalse() => JumpInput = false;

        public void SetInteractInputFalse() => InteractInput = false;

        public void SetJumpInputStopFalse() => JumpInputStop = false;

        private void CheckJumpInputHoldTime()
        {
            if (Time.time >= _jumpInputStartTime + _jumpInputHoldTime)
            {
                JumpInput = false;
            }
        }

        public void On1Press(InputAction.CallbackContext context) =>
            QualitySettings.vSyncCount = QualitySettings.vSyncCount == 0 ? 1 : 0;

        public void On2Press(InputAction.CallbackContext context) =>
            Application.targetFrameRate = 30;

        public void On3Press(InputAction.CallbackContext context) =>
            Application.targetFrameRate = 60;

        public void On4Press(InputAction.CallbackContext context) =>
            Application.targetFrameRate = 144;
    }
}
