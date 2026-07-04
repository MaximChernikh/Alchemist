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

        private static readonly System.Collections.Generic.Queue<PoisonCloudVfx> Pool = new System.Collections.Generic.Queue<PoisonCloudVfx>();

        public static PoisonCloudVfx Spawn(PoisonCloudVfx prefab, Vector3 position)
        {
            while (Pool.Count > 0)
            {
                var vfx = Pool.Dequeue();
                if (vfx != null)
                {
                    vfx.transform.position = position;
                    vfx.gameObject.SetActive(true);
                    return vfx;
                }
            }
            var go = Instantiate(prefab.gameObject, position, Quaternion.identity);
            go.SetActive(true);
            return go.GetComponent<PoisonCloudVfx>();
        }

        public void Recycle()
        {
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }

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
                Recycle();
        }
    }
}
