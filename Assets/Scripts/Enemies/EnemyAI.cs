using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 4.4f;

        Transform player;
        Rigidbody2D rb;
        float speedMultiplier = 1f;
        float slowEndTime;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        void Update()
        {
            if (Time.time >= slowEndTime && speedMultiplier < 1f)
                speedMultiplier = 1f;
        }

        void FixedUpdate()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (player == null)
                return;

            var dir = (player.position - transform.position).normalized;
            rb.linearVelocity = dir * moveSpeed * speedMultiplier;
        }

        public void ApplySlow(float multiplier, float duration)
        {
            speedMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
            slowEndTime = Time.time + duration;
        }

        public void SetMoveSpeed(float speed)
        {
            moveSpeed = speed;
        }
    }
}
