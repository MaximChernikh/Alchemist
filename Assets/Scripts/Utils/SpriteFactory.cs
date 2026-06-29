using UnityEngine;

namespace Alchemist.Utils
{
    public static class SpriteFactory
    {
        static readonly System.Collections.Generic.Dictionary<Color, Sprite> Cache = new();

        public static Sprite CreateSquare(Color color, int size = 32, float pixelsPerUnit = 32f)
        {
            if (Cache.TryGetValue(color, out var cached))
                return cached;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[size * size];
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = color;

            tex.SetPixels(pixels);
            tex.Apply();

            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[color] = sprite;
            return sprite;
        }

        public static Sprite CreateCircle(Color color, int size = 32, float pixelsPerUnit = 32f)
        {
            var key = new Color(color.r, color.g, color.b, color.a + 0.001f);
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var center = (size - 1) * 0.5f;
            var radius = size * 0.45f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - center;
                    var dy = y - center;
                    tex.SetPixel(x, y, dx * dx + dy * dy <= radius * radius ? color : Color.clear);
                }
            }

            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }
    }
}
