using Alchemist.Player;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class XPPickup : PickupBase
    {
        public static readonly System.Collections.Generic.List<XPPickup> ActivePickups = new System.Collections.Generic.List<XPPickup>();

        [SerializeField] int xpValue = 3;

        private Vector3 originalScale = Vector3.one;

        public int XpValue
        {
            get => xpValue;
            set
            {
                xpValue = value;
                UpdateVisuals();
            }
        }

        public void SetValue(int value)
        {
            xpValue = value;
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color col;
                if (xpValue >= 50)
                    col = new Color(1f, 0.7f, 0.1f); // Gold
                else if (xpValue >= 16)
                    col = new Color(0.7f, 0.3f, 1f); // Purple
                else if (xpValue >= 6)
                    col = new Color(0.2f, 0.95f, 0.4f); // Green
                else
                    col = new Color(0.3f, 0.85f, 1f); // Cyan/Blue

                sr.sprite = SpriteFactory.CreateCircle(col, 10, 32f);
            }
        }

        protected override void Start()
        {
            base.Start();
            ActivePickups.Add(this);
            originalScale = transform.localScale;
            
            // Set a fixed smaller scale for XP gems
            transform.localScale = originalScale * 0.6f;

            var sr = GetComponent<SpriteRenderer>();
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.4f), 10, 5);
            shadowSR.sortingOrder = sr != null ? sr.sortingOrder - 1 : 2;

            UpdateVisuals();
        }

        private void OnDestroy()
        {
            ActivePickups.Remove(this);
        }

        protected override bool OnCollected(Transform playerTransform)
        {
            if (playerTransform.TryGetComponent<PlayerXP>(out var xp))
            {
                xp.AddXp(xpValue);
                return true;
            }
            return false;
        }
    }
}
