using Alchemist.Player;
using Alchemist.Progression;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class IngredientPickup : MonoBehaviour
    {
        [SerializeField] IngredientType ingredientType = IngredientType.Herb;
        [SerializeField] float magnetRadius = 2.5f;
        [SerializeField] float magnetSpeed = 8f;
        [SerializeField] float collectRadius = 0.35f;

        Transform player;
        SpriteRenderer spriteRenderer;

        static readonly Color HerbColor = new(0.2f, 0.85f, 0.3f);
        static readonly Color CrystalColor = new(0.3f, 0.6f, 1f);
        static readonly Color EssenceColor = new(1f, 0.5f, 0.1f);

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetType(IngredientType type)
        {
            ingredientType = type;
            ApplyVisual();
        }

        void Start()
        {
            ApplyVisual();
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        void ApplyVisual()
        {
            if (spriteRenderer == null)
                return;

            var color = ingredientType switch
            {
                IngredientType.Herb => HerbColor,
                IngredientType.Crystal => CrystalColor,
                _ => EssenceColor
            };

            spriteRenderer.sprite = SpriteFactory.CreateCircle(color, 24, 32f);
            spriteRenderer.color = Color.white;
        }

        void Update()
        {
            var gm = Core.GameManager.Instance;
            if (gm != null && !gm.IsPlaying && !gm.IsHub)
                return;

            if (player == null)
                return;

            var toPlayer = player.position - transform.position;
            var dist = toPlayer.magnitude;

            if (dist <= collectRadius)
            {
                if (player.TryGetComponent<PlayerInventory>(out var inventory))
                    inventory.AddIngredient(ingredientType);
                Destroy(gameObject);
                return;
            }

            if (dist <= magnetRadius)
                transform.position += toPlayer.normalized * (magnetSpeed * Time.deltaTime);
        }
    }
}
