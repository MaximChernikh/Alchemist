using Alchemist.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Alchemist.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] float baseMoveSpeed = 5f;

        Rigidbody2D rb;
        Vector2 moveInput;
        InputAction moveAction;
        float speedMultiplier = 1f;

        public float MoveSpeed => baseMoveSpeed * speedMultiplier;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            moveAction = InputSystem.actions?.FindAction("Player/Move");
            moveAction?.Enable();
        }

        void OnDestroy()
        {
            moveAction?.Disable();
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying && !GameManager.Instance.IsHub)
            {
                moveInput = Vector2.zero;
                return;
            }

            moveInput = moveAction?.ReadValue<Vector2>() ?? ReadKeyboardFallback();
            if (moveInput.sqrMagnitude > 1f)
                moveInput.Normalize();
        }

        void FixedUpdate()
        {
            rb.linearVelocity = moveInput * MoveSpeed;
        }

        static Vector2 ReadKeyboardFallback()
        {
            var input = Vector2.zero;
            if (Keyboard.current == null)
                return input;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            return input;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0.1f, multiplier);
        }
    }
}
