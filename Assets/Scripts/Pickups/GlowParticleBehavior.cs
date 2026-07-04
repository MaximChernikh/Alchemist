using UnityEngine;

namespace Alchemist.Pickups
{
    public class GlowParticleBehavior : MonoBehaviour
    {
        public Color color;
        float lifetime = 1.2f;
        float elapsed;
        Vector3 speed;

        void Start()
        {
            speed = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0.3f, 0.6f), 0f);
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += speed * Time.deltaTime;
            
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(color.r, color.g, color.b, 1f - (elapsed / lifetime));
            }
        }
    }
}
