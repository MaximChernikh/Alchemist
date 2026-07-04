using Alchemist.UI;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class ChestPickup : PickupBase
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
                spriteRenderer.sprite = SpriteFactory.CreateChestSprite();
                spriteRenderer.color = Color.white;
            }

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.45f), 24, 12);
            shadowSR.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 2;
        }

        protected override bool OnCollected(Transform playerTransform)
        {
            if (ChestPanel.Instance != null)
            {
                ChestPanel.Instance.Show();
                return true;
            }
            return false;
        }
    }
}
