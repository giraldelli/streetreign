using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StreetsReign.Input
{
    public enum DirectionalContext
    {
        Neutral,
        Forward,
        Back,
        Side
    }

    /// <summary>
    /// Unifica entradas de Desktop (teclado/mouse/gamepad) e Mobile (botões/joystick na tela).
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }

        public event Action OnLightAttackPressed;
        public event Action OnHeavyAttackPressed;
        public event Action OnGrabPressed;
        public event Action OnJumpPressed;
        public event Action OnDodgePressed;
        public event Action OnCycleTargetPressed;
        public event Action OnClearTargetPressed;

        private Vector2 _virtualMove;

        private void Update()
        {
            Vector2 desktopMove = ReadDesktopMove();
            MoveInput = _virtualMove.sqrMagnitude > 0.01f ? Vector2.ClampMagnitude(_virtualMove, 1f) : desktopMove;

            ReadDesktopActions();
        }

        private Vector2 ReadDesktopMove()
        {
            Vector2 move = Vector2.zero;
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
            }
#if ENABLE_LEGACY_INPUT_MANAGER
            else
            {
                if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) move.x -= 1f;
                if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) move.x += 1f;
                if (UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow)) move.y += 1f;
                if (UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow)) move.y -= 1f;
            }
#endif

            Gamepad gp = Gamepad.current;
            if (gp != null)
            {
                Vector2 stick = gp.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.04f)
                {
                    move = stick;
                }
            }

            return Vector2.ClampMagnitude(move, 1f);
        }

        private void ReadDesktopActions()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad gp = Gamepad.current;

            bool light = false;
            bool heavy = false;
            bool grab = false;
            bool jump = false;
            bool dodge = false;
            bool cycleTarget = false;
            bool clearTarget = false;

            if (kb != null || mouse != null)
            {
                light = (kb != null && kb.jKey.wasPressedThisFrame)
                     || (mouse != null && mouse.leftButton.wasPressedThisFrame);
                heavy = (kb != null && kb.kKey.wasPressedThisFrame)
                     || (mouse != null && mouse.rightButton.wasPressedThisFrame);
                grab = kb != null && (kb.lKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame);
                jump = kb != null && kb.spaceKey.wasPressedThisFrame;
                dodge = kb != null && kb.leftShiftKey.wasPressedThisFrame;
                cycleTarget = (kb != null && kb.tabKey.wasPressedThisFrame)
                           || (mouse != null && mouse.middleButton.wasPressedThisFrame);
                clearTarget = kb != null && kb.qKey.wasPressedThisFrame;
            }
#if ENABLE_LEGACY_INPUT_MANAGER
            else
            {
                light = UnityEngine.Input.GetKeyDown(KeyCode.J) || UnityEngine.Input.GetMouseButtonDown(0);
                heavy = UnityEngine.Input.GetKeyDown(KeyCode.K) || UnityEngine.Input.GetMouseButtonDown(1);
                grab = UnityEngine.Input.GetKeyDown(KeyCode.L) || UnityEngine.Input.GetKeyDown(KeyCode.E);
                jump = UnityEngine.Input.GetKeyDown(KeyCode.Space);
                dodge = UnityEngine.Input.GetKeyDown(KeyCode.LeftShift);
                cycleTarget = UnityEngine.Input.GetKeyDown(KeyCode.Tab) || UnityEngine.Input.GetMouseButtonDown(2);
                clearTarget = UnityEngine.Input.GetKeyDown(KeyCode.Q);
            }
#endif

            if (gp != null)
            {
                light |= gp.buttonWest.wasPressedThisFrame;
                heavy |= gp.buttonNorth.wasPressedThisFrame;
                grab |= gp.rightShoulder.wasPressedThisFrame;
                jump |= gp.buttonSouth.wasPressedThisFrame;
                dodge |= gp.buttonEast.wasPressedThisFrame;
                cycleTarget |= gp.rightStickButton.wasPressedThisFrame;
                clearTarget |= gp.leftShoulder.wasPressedThisFrame;
            }

            if (light) OnLightAttackPressed?.Invoke();
            if (heavy) OnHeavyAttackPressed?.Invoke();
            if (grab) OnGrabPressed?.Invoke();
            if (jump) OnJumpPressed?.Invoke();
            if (dodge) OnDodgePressed?.Invoke();
            if (cycleTarget) OnCycleTargetPressed?.Invoke();
            if (clearTarget) OnClearTargetPressed?.Invoke();
        }

        /// <summary>
        /// Calcula a direção do input relativa à frente do personagem (para combos direcionais).
        /// </summary>
        public DirectionalContext GetDirectionalContext(Transform fighterTransform, Transform cameraTransform)
        {
            if (MoveInput.sqrMagnitude < 0.15f)
            {
                return DirectionalContext.Neutral;
            }

            Vector3 worldInput = GetWorldMoveDirection(cameraTransform);
            if (worldInput.sqrMagnitude < 0.01f)
            {
                return DirectionalContext.Neutral;
            }

            float dot = Vector3.Dot(fighterTransform.forward, worldInput.normalized);
            if (dot >= 0.45f) return DirectionalContext.Forward;
            if (dot <= -0.45f) return DirectionalContext.Back;
            return DirectionalContext.Side;
        }

        public Vector3 GetWorldMoveDirection(Transform cameraTransform)
        {
            if (MoveInput.sqrMagnitude < 0.001f) return Vector3.zero;

            if (cameraTransform == null)
            {
                return new Vector3(MoveInput.x, 0f, MoveInput.y).normalized;
            }

            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            return (camForward * MoveInput.y + camRight * MoveInput.x).normalized;
        }

        // Métodos públicos para controles virtuais Mobile
        public void SetVirtualMove(Vector2 input) => _virtualMove = Vector2.ClampMagnitude(input, 1f);
        public void TriggerLightAttack() => OnLightAttackPressed?.Invoke();
        public void TriggerHeavyAttack() => OnHeavyAttackPressed?.Invoke();
        public void TriggerGrab() => OnGrabPressed?.Invoke();
        public void TriggerJump() => OnJumpPressed?.Invoke();
        public void TriggerDodge() => OnDodgePressed?.Invoke();
        public void TriggerCycleTarget() => OnCycleTargetPressed?.Invoke();
        public void TriggerClearTarget() => OnClearTargetPressed?.Invoke();
    }
}
