using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Combat
{
    public class PoisonCloudVfx : MonoBehaviour
    {
        float duration = 0.35f;
        float maxRadius = 2f;
        float elapsed;
        SpriteRenderer spriteRenderer;

        public void Play(float radius, Color color)
        {
            maxRadius = radius;
            elapsed = 0f;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = SpriteFactory.CreateCircle(color, 64, 32f);
                spriteRenderer.sortingOrder = 2;
            }

            spriteRenderer.color = new Color(color.r, color.g, color.b, 0.45f);
            transform.localScale = Vector3.zero;
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            var t = Mathf.Clamp01(elapsed / duration);
            var scale = Mathf.Lerp(0.2f, maxRadius * 2f, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (spriteRenderer != null)
            {
                var c = spriteRenderer.color;
                c.a = Mathf.Lerp(0.45f, 0f, t);
                spriteRenderer.color = c;
            }

            if (elapsed >= duration)
                Destroy(gameObject);
        }
    }
}
