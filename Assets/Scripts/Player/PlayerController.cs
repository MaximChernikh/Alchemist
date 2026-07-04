using Alchemist.Core;
using Alchemist.Utils;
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

        private SpriteRenderer spriteRenderer;
        private float bobTimer;
        private float particleTimer;
        private float ghostTimer;

        public float MoveSpeed => baseMoveSpeed * speedMultiplier;
        public float SpeedMultiplier => speedMultiplier;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            moveAction = InputSystem.actions?.FindAction("Player/Move");
            moveAction?.Enable();
        }

        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = SpriteFactory.CreatePlayerSprite(Alchemist.UI.CauldronPanel.SelectedSkinColor);
                spriteRenderer.color = Color.white;
            }

            // Create shadow under the player
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.35f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.45f), 24, 12);
            shadowSR.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 1;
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

            // Visual breathing, tilt, dust, ghost trails
            if (GameManager.Instance != null && (GameManager.Instance.IsPlaying || GameManager.Instance.IsHub))
            {
                bobTimer += Time.deltaTime * (moveInput.sqrMagnitude > 0.01f ? 12f : 4f);
                
                if (moveInput.sqrMagnitude > 0.01f)
                {
                    // Tilt in movement direction
                    float targetAngle = -moveInput.x * 12f;
                    transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 0f, targetAngle), Time.deltaTime * 10f);
                    
                    // Scale remains standard
                    transform.localScale = Vector3.one;

                    // Feet dust particles
                    particleTimer -= Time.deltaTime;
                    if (particleTimer <= 0f)
                    {
                        particleTimer = 0.15f;
                        GameVfxManager.EnsureExists();
                        GameVfxManager.Instance.SpawnTrail(transform.position - new Vector3(0f, 0.3f, 0f), new Color(0.8f, 0.8f, 0.82f, 0.25f), 0.16f);
                    }

                    // Ghost trails if running fast
                    if (speedMultiplier > 1.15f)
                    {
                        ghostTimer -= Time.deltaTime;
                        if (ghostTimer <= 0f)
                        {
                            ghostTimer = 0.08f;
                            if (spriteRenderer != null)
                            {
                                GameVfxManager.EnsureExists();
                                GameVfxManager.Instance.SpawnGhostTrail(transform.position, spriteRenderer.sprite, transform.localScale, Alchemist.UI.CauldronPanel.SelectedSkinColor);
                            }
                        }
                    }
                }
                else
                {
                    // Reset tilt
                    transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * 10f);
                    
                    // Reset scale in idle
                    transform.localScale = Vector3.one;
                }
            }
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
