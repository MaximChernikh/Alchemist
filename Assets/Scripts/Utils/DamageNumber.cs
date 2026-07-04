using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.Utils
{
    public class DamageNumber : MonoBehaviour
    {
        private float lifetime = 0.8f;
        private float elapsed;
        private Vector3 velocity;
        private Text textComponent;
        private Canvas canvas;
        private float baseScale = 0.0025f;

        private static readonly System.Collections.Generic.Queue<DamageNumber> Pool = new System.Collections.Generic.Queue<DamageNumber>();

        public static void Create(Vector3 position, string text, Color color)
        {
            while (Pool.Count > 0)
            {
                var dn = Pool.Dequeue();
                if (dn != null)
                {
                    dn.gameObject.SetActive(true);
                    dn.transform.position = position + (Vector3)(Random.insideUnitCircle * 0.2f);
                    dn.ResetState(text, color);
                    return;
                }
            }

            var go = new GameObject("DamageNumber");
            go.transform.position = position + (Vector3)(Random.insideUnitCircle * 0.2f);
            
            var newDn = go.AddComponent<DamageNumber>();
            newDn.Setup(text, color);
        }

        private void ResetState(string text, Color color)
        {
            elapsed = 0f;
            if (textComponent != null)
            {
                textComponent.text = text;
                textComponent.color = color;
            }
            velocity = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(1.8f, 2.6f), 0f);
            transform.localScale = Vector3.one * (baseScale * 1.2f);
        }

        private void Setup(string text, Color color)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            
            var rect = GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 50);
            rect.localScale = Vector3.one * baseScale;

            gameObject.AddComponent<CanvasScaler>();

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(transform, false);
            var textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            textComponent = textGo.AddComponent<Text>();
            textComponent.font = Alchemist.UI.UIFont.Legacy;
            textComponent.text = text;
            textComponent.fontSize = 24;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = color;
            textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;

            var outline = textGo.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.75f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            velocity = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(1.8f, 2.6f), 0f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                gameObject.SetActive(false);
                Pool.Enqueue(this);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            velocity.y -= 4f * Time.deltaTime;
            
            float t = elapsed / lifetime;
            transform.localScale = Vector3.one * (baseScale * Mathf.Lerp(1.2f, 0.6f, t));

            if (textComponent != null)
            {
                var c = textComponent.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                textComponent.color = c;
            }
        }
    }
}
