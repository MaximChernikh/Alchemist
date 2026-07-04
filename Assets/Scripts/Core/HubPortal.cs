using Alchemist.Core;
using Alchemist.Progression;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Core
{
    public class HubPortal : MonoBehaviour
    {
        [SerializeField] float interactRadius = 1.4f;

        Transform player;
        SpriteRenderer spriteRenderer;
        bool visible = true;

        public void Initialize(Transform playerTransform)
        {
            player = playerTransform;
        }

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (!visible || player == null || GameManager.Instance == null || !GameManager.Instance.IsHub)
                return;

            // Rotate portal
            transform.Rotate(0f, 0f, -40f * Time.deltaTime);

            var dist = Vector2.Distance(transform.position, player.position);
            
            float baseScale = 1.5f;
            float pulse = 1f;
            if (dist <= interactRadius * 2f)
            {
                pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.1f;
                // Spin faster
                transform.Rotate(0f, 0f, -70f * Time.deltaTime);
            }
            transform.localScale = Vector3.one * (baseScale * pulse);

            if (dist <= interactRadius && (UnityEngine.InputSystem.Keyboard.current?.eKey.wasPressedThisFrame ?? false))
                GameManager.Instance.StartRun();
        }

        public void SetVisible(bool value)
        {
            visible = value;
            if (spriteRenderer != null)
                spriteRenderer.enabled = value;

            var col = GetComponent<CircleCollider2D>();
            if (col != null)
                col.enabled = value;
        }

        public static HubPortal Create(Transform player)
        {
            var go = new GameObject("HubPortal");
            go.transform.position = new Vector3(0f, -5f, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreatePortalSprite(32f);
            sr.sortingOrder = 1;
            go.transform.localScale = Vector3.one * 1.5f;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 1.2f;

            var portal = go.AddComponent<HubPortal>();
            portal.Initialize(player);
            return portal;
        }
    }
}
