using Alchemist.Player;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class HeartPickup : PickupBase
    {
        SpriteRenderer spriteRenderer;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        protected override void Start()
        {
            base.Start();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = SpriteFactory.CreateHeartSprite();
                spriteRenderer.color = Color.white;
            }

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.2f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.45f), 16, 8);
            shadowSR.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 2;
        }

        protected override bool OnCollected(Transform playerTransform)
        {
            playerTransform.GetComponent<PlayerHealth>()?.Heal(1f);
            return true;
        }
    }
}
