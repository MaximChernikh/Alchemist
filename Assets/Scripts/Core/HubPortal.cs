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

            var dist = Vector2.Distance(transform.position, player.position);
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
            sr.sprite = SpriteFactory.CreateSquare(new Color(0.35f, 0.15f, 0.65f), 32, 32f);
            sr.sortingOrder = 1;
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = new Vector2(2.5f, 0.6f);

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 1.2f;

            var portal = go.AddComponent<HubPortal>();
            portal.Initialize(player);
            return portal;
        }
    }
}
