using UnityEngine;

namespace Alchemist.Utils
{
    public class VfxParticle : MonoBehaviour
    {
        private float lifetime;
        private float elapsed;
        private Vector3 velocity;
        private Vector3 startScale;
        private Vector3 endScale;
        private Color startColor;
        private Color endColor;
        private SpriteRenderer sr;

        public void Initialize(Sprite sprite, Vector3 startPos, Vector3 vel, float life, Vector3 sScale, Vector3 eScale, Color sColor, Color eColor, int sortOrder = 6)
        {
            transform.position = startPos;
            velocity = vel;
            lifetime = life;
            startScale = sScale;
            endScale = eScale;
            startColor = sColor;
            endColor = eColor;
            elapsed = 0f;

            transform.localScale = startScale;

            sr = GetComponent<SpriteRenderer>();
            if (sr == null)
                sr = gameObject.AddComponent<SpriteRenderer>();

            sr.sprite = sprite;
            sr.color = startColor;
            sr.sortingOrder = sortOrder;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            
            float t = elapsed / lifetime;
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            if (sr != null)
                sr.color = Color.Lerp(startColor, endColor, t);
        }
    }

    public class GameVfxManager : MonoBehaviour
    {
        public static GameVfxManager Instance { get; private set; }

        public static void EnsureExists()
        {
            if (Instance == null)
            {
                var go = new GameObject("GameVfxManager");
                Instance = go.AddComponent<GameVfxManager>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        public void SpawnBurst(Vector3 position, int count, Color color, float size = 0.25f)
        {
            var dotSprite = SpriteFactory.CreateCircle(Color.white, 8, 32f);
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("BurstParticle");
                var vp = go.AddComponent<VfxParticle>();
                var vel = Random.insideUnitCircle.normalized * Random.Range(1f, 3.5f);
                var life = Random.Range(0.2f, 0.4f);
                vp.Initialize(dotSprite, position, vel, life, Vector3.one * size, Vector3.zero, color, new Color(color.r, color.g, color.b, 0f));
            }
        }

        public void SpawnTrail(Vector3 position, Color color, float size = 0.15f)
        {
            var dotSprite = SpriteFactory.CreateCircle(Color.white, 8, 32f);
            var go = new GameObject("TrailParticle");
            var vp = go.AddComponent<VfxParticle>();
            var vel = (Vector3)(Random.insideUnitCircle * 0.4f);
            var life = Random.Range(0.2f, 0.4f);
            vp.Initialize(dotSprite, position, vel, life, Vector3.one * size, Vector3.zero, color, new Color(color.r, color.g, color.b, 0f), 4);
        }

        public void SpawnGhostTrail(Vector3 position, Sprite sprite, Vector3 scale, Color color, float life = 0.3f)
        {
            if (sprite == null) return;
            var go = new GameObject("GhostTrail");
            var vp = go.AddComponent<VfxParticle>();
            vp.Initialize(sprite, position, Vector3.zero, life, scale, scale, new Color(color.r, color.g, color.b, 0.35f), new Color(color.r, color.g, color.b, 0f), 8);
        }

        public void ShakeCamera(float duration = 0.2f, float amount = 0.2f)
        {
            var camFollow = Camera.main?.GetComponent<Alchemist.Player.CameraFollow>();
            camFollow?.Shake(duration, amount);
        }
    }
}
