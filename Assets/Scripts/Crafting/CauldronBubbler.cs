using UnityEngine;

namespace Alchemist.Crafting
{
    public class CauldronBubbler : MonoBehaviour
    {
        private float spawnTimer;

        private void Update()
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = Random.Range(0.25f, 0.6f);
                SpawnBubble();
            }
        }

        private void SpawnBubble()
        {
            var bubble = new GameObject("CauldronBubble");
            // cauldron fluid offset position
            bubble.transform.position = transform.position + new Vector3(Random.Range(-0.5f, 0.5f), 0.35f, 0f);
            bubble.transform.localScale = Vector3.one * Random.Range(0.08f, 0.18f);

            var sr = bubble.AddComponent<SpriteRenderer>();
            sr.sprite = Alchemist.Utils.SpriteFactory.CreateCircle(new Color(0.35f, 0.9f, 0.35f, 0.8f), 8, 32f);
            sr.sortingOrder = 2;

            var bubbleBh = bubble.AddComponent<BubbleBehavior>();
            bubbleBh.velocity = new Vector3(Random.Range(-0.12f, 0.12f), Random.Range(0.3f, 0.6f), 0f);
            bubbleBh.lifetime = Random.Range(0.6f, 1.3f);
        }
    }

    public class BubbleBehavior : MonoBehaviour
    {
        public Vector3 velocity;
        public float lifetime;
        private float elapsed;

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            transform.localScale = transform.localScale * (1f - Time.deltaTime * 0.4f);
            
            float t = elapsed / lifetime;
            if (TryGetComponent<SpriteRenderer>(out var sr))
            {
                var c = sr.color;
                c.a = Mathf.Lerp(0.8f, 0f, t);
                sr.color = c;
            }
        }
    }
}
