using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Progression;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class IngredientPickup : PickupBase
    {
        [SerializeField] IngredientType ingredientType = IngredientType.Herb;

        SpriteRenderer spriteRenderer;
        Transform visualChild;
        float particleTimer;

        static readonly Color HerbColor = new(0.2f, 0.85f, 0.3f);
        static readonly Color CrystalColor = new(0.3f, 0.6f, 1f);
        static readonly Color EssenceColor = new(1f, 0.5f, 0.1f);

        /// <summary>Ingredients can be picked up in Hub for crafting.</summary>
        protected override bool ActiveInHub => true;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetType(IngredientType type)
        {
            ingredientType = type;
            ApplyVisual();
        }

        protected override void Start()
        {
            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(transform, false);
            visualChild = visualGo.transform;

            var parentSR = GetComponent<SpriteRenderer>();
            if (parentSR != null)
            {
                var childSR = visualGo.AddComponent<SpriteRenderer>();
                childSR.sprite = parentSR.sprite;
                childSR.color = parentSR.color;
                childSR.sortingOrder = parentSR.sortingOrder;
                spriteRenderer = childSR;
                Destroy(parentSR);
            }

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.2f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.45f), 16, 8);
            shadowSR.sortingOrder = 1;

            base.Start();
            ApplyVisual();
        }

        protected override void Update()
        {
            base.Update();

            var gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying && !(ActiveInHub && gm.IsHub))
                return;

            if (visualChild != null)
            {
                visualChild.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 4f) * 0.15f, 0f);
                visualChild.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 5f) * 0.12f);
            }

            EmitGlowParticles();
        }

        void EmitGlowParticles()
        {
            particleTimer -= Time.deltaTime;
            if (particleTimer <= 0f)
            {
                particleTimer = Random.Range(0.6f, 1.2f);
                CreateGlowParticle();
            }
        }

        void CreateGlowParticle()
        {
            var color = ingredientType switch
            {
                IngredientType.Herb => HerbColor,
                IngredientType.Crystal => CrystalColor,
                _ => EssenceColor
            };

            var p = new GameObject("GlowParticle");
            p.transform.position = transform.position + (Vector3)(Random.insideUnitCircle * 0.3f);
            p.transform.localScale = Vector3.one * Random.Range(0.1f, 0.2f);

            var sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(color, 8, 32f);
            sr.color = color;
            sr.sortingOrder = 2;

            var behavior = p.AddComponent<GlowParticleBehavior>();
            behavior.color = color;
        }

        void ApplyVisual()
        {
            if (spriteRenderer == null)
                return;

            spriteRenderer.sprite = SpriteFactory.CreateIngredientSprite(ingredientType, 32f, true);
            spriteRenderer.color = Color.white;
        }

        protected override bool CanMagnetize
        {
            get
            {
                if (player == null) return false;
                var inv = player.GetComponent<PlayerInventory>();
                return inv == null || inv.TotalCount < inv.MaxCapacity;
            }
        }

        protected override bool OnCollected(Transform playerTransform)
        {
            if (playerTransform.TryGetComponent<PlayerInventory>(out var inventory))
                return inventory.AddIngredient(ingredientType);
            return false;
        }
    }
}
