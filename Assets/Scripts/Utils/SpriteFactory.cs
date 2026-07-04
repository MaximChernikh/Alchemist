using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Alchemist.Utils
{
    public static class SpriteFactory
    {
        static readonly Dictionary<string, Sprite> Cache = new();

        public static Sprite LoadSpriteFromFile(string relativePath, float targetWorldSize = 1.0f)
        {
            var key = $"file_{relativePath}_{targetWorldSize}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            // 1. Try Resources.Load first (essential for built player standalones)
            string resourcesPath = relativePath;
            if (resourcesPath.EndsWith(".png"))
                resourcesPath = resourcesPath.Substring(0, resourcesPath.Length - 4);
            if (resourcesPath.EndsWith(".jpg"))
                resourcesPath = resourcesPath.Substring(0, resourcesPath.Length - 4);

            var loadedSprite = Resources.Load<Sprite>(resourcesPath);
            if (loadedSprite != null)
            {
                var tex = loadedSprite.texture;
                if (tex != null)
                {
                    tex.filterMode = FilterMode.Bilinear;
                }
                float ppu = loadedSprite.rect.width / targetWorldSize;
                var sprite = CreateSprite(tex, loadedSprite.rect, new Vector2(0.5f, 0.5f), ppu);
                Cache[key] = sprite;
                return sprite;
            }

            // 2. Fallback to standard Application.dataPath reading (useful for Editor workflow)
            string fullPath = Path.Combine(Application.dataPath, relativePath);
            if (!File.Exists(fullPath))
            {
                return null;
            }

            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                tex.LoadImage(bytes);
                tex.Apply(true, false);
                
                float ppu = tex.width / targetWorldSize;
                var sprite = CreateSprite(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
                Cache[key] = sprite;
                return sprite;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load sprite from {fullPath}: {e.Message}");
                return null;
            }
        }

        private static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit)
        {
            return Sprite.Create(texture, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        public static Sprite CreateSquare(Color color, int size = 32, float pixelsPerUnit = 32f)
        {
            var key = $"sq_{color.r:F3}_{color.g:F3}_{color.b:F3}_{color.a:F3}_{size}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[size * size];
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = color;

            tex.SetPixels(pixels);
            tex.Apply();

            var sprite = CreateSprite(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateCircle(Color color, int size = 32, float pixelsPerUnit = 32f)
        {
            var key = $"cir_{color.r:F3}_{color.g:F3}_{color.b:F3}_{color.a:F3}_{size}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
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
            var sprite = CreateSprite(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateShadow(Color color, int width = 32, int height = 16, float pixelsPerUnit = 32f)
        {
            var key = $"shadow_{color.r:F3}_{color.g:F3}_{color.b:F3}_{color.a:F3}_{width}_{height}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int w = width * 4;
            int h = height * 4;
            float ppu = pixelsPerUnit * 4f;

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var cx = (w - 1) * 0.5f;
            var cy = (h - 1) * 0.5f;
            var rx = w * 0.45f;
            var ry = h * 0.45f;

            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    var factor = (dx * dx) / (rx * rx) + (dy * dy) / (ry * ry);
                    if (factor <= 1f)
                    {
                        float edgeFade = Mathf.Clamp01((1f - factor) * 4f);
                        var alpha = color.a * Mathf.Lerp(1f, 0.1f, factor) * edgeFade;
                        tex.SetPixel(x, y, new Color(color.r, color.g, color.b, alpha));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }

            tex.Apply();
            var sprite = CreateSprite(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateEnemyShadow(int width = 32, int height = 16, float pixelsPerUnit = 32f)
        {
            var key = $"enemyshadow_{width}_{height}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int w = width * 4;
            int h = height * 4;
            float ppu = pixelsPerUnit * 4f;

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var cx = (w - 1) * 0.5f;
            var cy = (h - 1) * 0.5f;
            var rx = w * 0.45f;
            var ry = h * 0.45f;

            Color shadowCol = new Color(0f, 0f, 0f, 0.45f);
            Color glowCol = new Color(0.9f, 0.1f, 0.15f, 0.55f);

            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    var factor = (dx * dx) / (rx * rx) + (dy * dy) / (ry * ry);
                    if (factor <= 1f)
                    {
                        float edgeFade = Mathf.Clamp01((1f - factor) * 4f);
                        Color col = Color.Lerp(shadowCol, glowCol, factor);
                        col.a *= edgeFade;
                        tex.SetPixel(x, y, col);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }

            tex.Apply();
            var sprite = CreateSprite(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreatePlayerSprite(Color robeColor, float pixelsPerUnit = 32f)
        {
            var key = $"player_{robeColor.r:F3}_{robeColor.g:F3}_{robeColor.b:F3}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var artistSprite = LoadSpriteFromFile("Art/Персонаж/Покой.png", 1.3f);
            if (artistSprite != null)
            {
                Cache[key] = artistSprite;
                return artistSprite;
            }

            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color hoodColor = new Color(0.24f, 0.16f, 0.10f);
            Color coatColor = robeColor;
            Color gogglesFrame = new Color(0.85f, 0.65f, 0.15f);
            Color gogglesLens = new Color(0f, 0.95f, 1f);
            Color strapColor = new Color(0.1f, 0.1f, 0.1f);
            Color skinColor = new Color(0.96f, 0.8f, 0.69f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pxColor = Color.clear;
                    float dx = x - 15.5f;

                    if (y >= 2 && y <= 13)
                    {
                        float halfW = (13 - y) * 0.55f + 4.5f;
                        if (Mathf.Abs(dx) <= halfW)
                        {
                            pxColor = coatColor;
                            if (Mathf.Abs(dx) < 1f)
                                pxColor = coatColor * 0.8f;
                        }

                        if (y >= 6 && y <= 8)
                        {
                            if (Mathf.Abs(dx) >= 3.5f && Mathf.Abs(dx) <= 5.5f)
                            {
                                pxColor = (dx < 0) ? new Color(0.35f, 0.9f, 0.35f) : new Color(1f, 0.3f, 0.2f);
                            }
                        }
                    }

                    if (y >= 13 && y <= 28)
                    {
                        float halfW = 7f;
                        if (y >= 20)
                        {
                            float ndy = (y - 20) / 8f;
                            halfW = 7f * Mathf.Sqrt(1f - ndy * ndy * 0.9f);
                        }
                        if (Mathf.Abs(dx) <= halfW)
                        {
                            pxColor = hoodColor;
                            if (y >= 15 && y <= 21 && Mathf.Abs(dx) <= 4.5f)
                            {
                                pxColor = skinColor * 0.75f;
                            }
                        }
                    }

                    if (y >= 18 && y <= 21)
                    {
                        float distL = (dx + 4f) * (dx + 4f) + (y - 19.5f) * (y - 19.5f);
                        float distR = (dx - 4f) * (dx - 4f) + (y - 19.5f) * (y - 19.5f);

                        if (distL <= 3.5f || distR <= 3.5f)
                        {
                            pxColor = gogglesLens;
                        }
                        else if (distL <= 8f || distR <= 8f)
                        {
                            pxColor = gogglesFrame;
                        }
                        else if (y == 19 && Mathf.Abs(dx) <= 7.5f)
                        {
                            pxColor = strapColor;
                        }
                    }

                    tex.SetPixel(x, y, pxColor);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateEnemySprite(Alchemist.Enemies.EnemyKind kind, Color baseColor, float pixelsPerUnit = 32f)
        {
            var key = $"enemy_{kind}_{baseColor.r:F3}_{baseColor.g:F3}_{baseColor.b:F3}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            string path = kind switch
            {
                Alchemist.Enemies.EnemyKind.Slime => "Art/Мобы/Слизень/Покой.png",
                Alchemist.Enemies.EnemyKind.Swarm => "Art/Мобы/Рой/Универсально.png",
                Alchemist.Enemies.EnemyKind.Brute => "Art/Мобы/Громила/Покой.png",
                Alchemist.Enemies.EnemyKind.Elite => "Art/Мобы/Громила/Покой.png",
                Alchemist.Enemies.EnemyKind.Archer => "Art/Мобы/Маг/Универсально.png",
                Alchemist.Enemies.EnemyKind.MiniBoss => "Art/Мобы/Маг/Универсально.png",
                _ => null
            };

            float targetSize = kind switch
            {
                Alchemist.Enemies.EnemyKind.Slime => 1.3f,
                Alchemist.Enemies.EnemyKind.Swarm => 1.1f,
                Alchemist.Enemies.EnemyKind.Brute => 2.5f,
                Alchemist.Enemies.EnemyKind.Elite => 2.2f,
                Alchemist.Enemies.EnemyKind.Archer => 1.3f,
                Alchemist.Enemies.EnemyKind.MiniBoss => 3.2f,
                _ => 1.0f
            };

            if (path != null)
            {
                var artistSprite = LoadSpriteFromFile(path, targetSize);
                if (artistSprite != null)
                {
                    Cache[key] = artistSprite;
                    return artistSprite;
                }
            }

            int size = 32;
            if (kind == Alchemist.Enemies.EnemyKind.Brute) size = 48;
            if (kind == Alchemist.Enemies.EnemyKind.MiniBoss) size = 64;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            float cx = (size - 1) * 0.5f;
            float cy = (size - 1) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pxColor = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;

                    switch (kind)
                    {
                        case Alchemist.Enemies.EnemyKind.Slime:
                            if (y >= 4 && y <= 24)
                            {
                                float h = 20f;
                                float w = 11f;
                                float ndy = (y - 4f) / h;
                                float halfW = w * Mathf.Sqrt(1f - ndy * ndy * 0.8f);
                                if (Mathf.Abs(dx) <= halfW)
                                {
                                    pxColor = baseColor;
                                    if (dx * dx + (dy - 4) * (dy - 4) <= 16)
                                        pxColor = baseColor * 0.8f;
                                    if (dx < -3 && dy > 4)
                                        pxColor = Color.white;
                                }
                            }
                            if (y == 13 && (x == 12 || x == 18))
                            {
                                pxColor = Color.black;
                            }
                            break;

                        case Alchemist.Enemies.EnemyKind.Swarm:
                            float bodyW = 2.5f;
                            if (Mathf.Abs(dx) <= bodyW && Mathf.Abs(dy) <= 5f)
                            {
                                pxColor = baseColor;
                            }
                            float wingY = Mathf.Sin(Mathf.Abs(dx) * 0.4f) * 4f;
                            if (Mathf.Abs(dx) > bodyW && Mathf.Abs(dy - wingY) < 1.5f && Mathf.Abs(dx) < 13f)
                            {
                                pxColor = baseColor * 0.7f;
                            }
                            if (y == 17 && (x == 14 || x == 16))
                            {
                                pxColor = Color.red;
                            }
                            break;

                        case Alchemist.Enemies.EnemyKind.Brute:
                            if (Mathf.Abs(dx) <= 16f && Mathf.Abs(dy) <= 16f)
                            {
                                pxColor = baseColor;
                                if (((x + y) % 10 == 0 || (x - y) % 12 == 0) && Mathf.Abs(dx) < 14f && Mathf.Abs(dy) < 14f)
                                {
                                    pxColor = new Color(1f, 0.4f, 0f);
                                }
                                else if (dx > 8f || dy < -8f)
                                {
                                    pxColor = baseColor * 0.65f;
                                }
                            }
                            break;

                        case Alchemist.Enemies.EnemyKind.Elite:
                            if (y >= 8 && y <= 22)
                            {
                                if (Mathf.Abs(dx) <= 6f)
                                {
                                    pxColor = new Color(0.7f, 0.7f, 0.78f);
                                    if (y == 15 && Mathf.Abs(dx) < 4f)
                                        pxColor = new Color(0.1f, 0.1f, 0.15f);
                                }
                            }
                            if (y >= 2 && y < 8)
                            {
                                float halfW = y * 0.7f;
                                if (Mathf.Abs(dx) <= halfW)
                                    pxColor = baseColor * 0.9f;
                            }
                            if (y >= 23 && y <= 27)
                            {
                                if (Mathf.Abs(dx) <= 5f)
                                {
                                    pxColor = new Color(0.95f, 0.75f, 0.15f);
                                    if (y == 27 && (x == 12 || x == 14 || x == 16 || x == 18))
                                        pxColor = Color.clear;
                                }
                            }
                            break;

                        case Alchemist.Enemies.EnemyKind.Archer:
                            if (y >= 6 && y <= 24)
                            {
                                float halfW = (24 - y) * 0.4f + 3f;
                                if (Mathf.Abs(dx) <= halfW)
                                    pxColor = baseColor;
                            }
                            if (x >= 8 && x <= 11 && y >= 10 && y <= 20)
                            {
                                float bowLine = 9f + Mathf.Sin((y - 15f) * 0.3f) * 2f;
                                if (Mathf.Abs(x - bowLine) < 1f)
                                    pxColor = new Color(0.6f, 0.4f, 0.2f);
                            }
                            break;

                        case Alchemist.Enemies.EnemyKind.MiniBoss:
                            if (dx * dx + dy * dy <= 400f)
                            {
                                pxColor = baseColor;
                                if (dx > 6f || dy < -6f)
                                    pxColor = baseColor * 0.7f;
                            }
                            if (y >= 38)
                            {
                                float hornXLeft = cx - 12f - (y - 38f) * 0.6f;
                                float hornXRight = cx + 12f + (y - 38f) * 0.6f;
                                if ((Mathf.Abs(x - hornXLeft) < 3.5f || Mathf.Abs(x - hornXRight) < 3.5f) && y < 58)
                                    pxColor = new Color(0.9f, 0.9f, 0.9f);
                            }
                            if (y == 28 && (x == 24 || x == 38))
                            {
                                pxColor = new Color(1f, 0.1f, 0.1f);
                            }
                            break;
                    }

                    tex.SetPixel(x, y, pxColor);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreatePotionSprite(Alchemist.Progression.PotionType type, Color fluidColor, float pixelsPerUnit = 32f)
        {
            var key = $"potion_{type}_{fluidColor.r:F3}_{fluidColor.g:F3}_{fluidColor.b:F3}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var artistSprite = LoadSpriteFromFile("Art/Зелья (под вопросом)/Общее.png", 0.7f);
            if (artistSprite != null)
            {
                Cache[key] = artistSprite;
                return artistSprite;
            }

            int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            float cx = 15.5f;
            float cy = 11.5f;
            float radius = 10f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pxColor = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;

                    // Round flask bottom
                    bool inFlaskBody = (dx * dx + dy * dy <= radius * radius);
                    
                    // Flask Neck
                    bool inNeck = (x >= 12 && x <= 19 && y >= 20 && y <= 26);
                    // Flask Rim
                    bool inRim = (x >= 10 && x <= 21 && y >= 27 && y <= 29);

                    if (inFlaskBody || inNeck || inRim)
                    {
                        // Cork
                        if (inNeck && y >= 24 && y <= 26)
                        {
                            pxColor = new Color(0.55f, 0.35f, 0.2f); // Wood cork
                        }
                        else
                        {
                            // Glass borders vs inside
                            bool isBorder = false;
                            if (inFlaskBody && (dx * dx + dy * dy >= (radius - 1.5f) * (radius - 1.5f)))
                                isBorder = true;
                            if (inNeck && (x == 12 || x == 19))
                                isBorder = true;
                            if (inRim && (y == 29 || x == 10 || x == 21))
                                isBorder = true;

                            if (isBorder)
                            {
                                pxColor = new Color(0.85f, 0.9f, 0.95f, 0.85f); // Glass light grey
                            }
                            else
                            {
                                // Inside glass cavity
                                pxColor = new Color(0.95f, 0.95f, 1f, 0.15f); // transparent empty air

                                // Fluid level (fill up to y = 16)
                                if (y <= 16 && inFlaskBody)
                                {
                                    pxColor = fluidColor;
                                    // Add bubbles
                                    if ((x + y * 7) % 13 == 0)
                                        pxColor = Color.white; // bubble highlight
                                }
                            }
                        }
                    }

                    // Shimmer/shine on glass (top left curves)
                    if (inFlaskBody && dx < -3f && dy > 3f && dx * dx + dy * dy < (radius - 2f) * (radius - 2f) && dx * dx + dy * dy > (radius - 4.5f) * (radius - 4.5f))
                    {
                        pxColor = Color.white;
                    }

                    tex.SetPixel(x, y, pxColor);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateIngredientSprite(Alchemist.Progression.IngredientType type, float pixelsPerUnit = 32f, bool onGround = false)
        {
            var key = $"ingredient_{type}_{(onGround ? "ground" : "inv")}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            string path = type switch
            {
                Alchemist.Progression.IngredientType.Herb => "Art/Ингридиенты/Трава/Универсально.png",
                Alchemist.Progression.IngredientType.Crystal => "Art/Ингридиенты/Кристал/Универсально.png",
                _ => onGround ? "Art/Ингридиенты/Эссенция/На земле.png" : "Art/Ингридиенты/Эссенция/В инвентаре.png"
            };

            var artistSprite = LoadSpriteFromFile(path, 0.6f);
            if (artistSprite != null)
            {
                Cache[key] = artistSprite;
                return artistSprite;
            }

            int size = 24;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            float cx = 11.5f;
            float cy = 11.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pxColor = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;

                    switch (type)
                    {
                        case Alchemist.Progression.IngredientType.Herb:
                            float stemX = cx - Mathf.Sin((y - 2f) * 0.15f) * 2f;
                            if (Mathf.Abs(x - stemX) < 1f && y >= 3 && y <= 20)
                            {
                                pxColor = new Color(0.1f, 0.5f, 0.15f);
                            }
                            float dist1 = (x - 7) * (x - 7) + (y - 12) * (y - 12);
                            float dist2 = (x - 16) * (x - 16) + (y - 11) * (y - 11);
                            float dist3 = (x - 11) * (x - 11) + (y - 18) * (y - 18);
                            if (dist1 <= 10f || dist2 <= 9f || dist3 <= 12f)
                            {
                                pxColor = new Color(0.2f, 0.8f, 0.35f);
                                if (dist1 < 3f || dist2 < 2f || dist3 < 4f)
                                    pxColor = new Color(0.4f, 0.95f, 0.5f);
                            }
                            break;

                        case Alchemist.Progression.IngredientType.Crystal:
                            if (Mathf.Abs(dx) + Mathf.Abs(dy) <= 8f)
                            {
                                pxColor = new Color(0.3f, 0.65f, 1f);
                                if (dx < 0f && dy > 0f)
                                    pxColor = new Color(0.6f, 0.85f, 1f);
                                if (dx > 2f || dy < -2f)
                                    pxColor = new Color(0.15f, 0.45f, 0.8f);
                                if (Mathf.Abs(dx) < 2f && Mathf.Abs(dy) < 2f)
                                    pxColor = Color.white;
                            }
                            break;

                        case Alchemist.Progression.IngredientType.Essence:
                            float distF = dx * dx + dy * dy;
                            if (distF <= 36f)
                            {
                                pxColor = new Color(1f, 0.55f, 0.1f);
                                if (distF <= 12f)
                                    pxColor = new Color(1f, 0.9f, 0.25f);
                            }
                            if (y >= 13 && Mathf.Abs(dx) <= (20 - y) * 0.7f && y < 22)
                            {
                                pxColor = new Color(1f, 0.3f, 0.05f);
                            }
                            break;
                    }

                    tex.SetPixel(x, y, pxColor);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateTileSprite(Color baseColor, float pixelsPerUnit = 32f)
        {
            var key = $"tile_{baseColor.r:F3}_{baseColor.g:F3}_{baseColor.b:F3}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 64f; // keep tile at 2x2 size in world!

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pxColor = baseColor;
                    
                    float edgeX = Mathf.Min(x, size - 1 - x);
                    float edgeY = Mathf.Min(y, size - 1 - y);
                    float edgeDist = Mathf.Min(edgeX, edgeY);

                    if (edgeDist < 4f)
                    {
                        float t = edgeDist / 4f;
                        bool isLight = (x < y && x < size - 1 - y) || (y < x && y < size - 1 - x);
                        Color borderCol = isLight ? baseColor * 1.25f : baseColor * 0.6f;
                        pxColor = Color.Lerp(borderCol, baseColor, t);
                    }
                    else
                    {
                        float noise = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.08f - 0.04f;
                        pxColor = new Color(
                            Mathf.Clamp01(baseColor.r + noise),
                            Mathf.Clamp01(baseColor.g + noise),
                            Mathf.Clamp01(baseColor.b + noise)
                        );
                    }

                    tex.SetPixel(x, y, pxColor);
                }
            }

            tex.Apply();
            var sprite = CreateSprite(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateHeartSprite(float pixelsPerUnit = 32f)
        {
            var key = "heart";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 128f; // normalize size to 1x1

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color ruby = new Color(0.85f, 0.15f, 0.25f);
            Color shadowRuby = new Color(0.55f, 0.05f, 0.1f);
            Color glass = new Color(0.85f, 0.9f, 0.95f, 0.9f);
            Color emptyCavity = new Color(0.08f, 0.08f, 0.12f, 0.4f);
            Color capColor = new Color(0.6f, 0.62f, 0.65f);

            float cx = 63.5f;
            float cy = 55f;
            float r = 40f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color px = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;

                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    bool inVialBody = dist <= r;

                    bool inNeck = (x >= 50 && x <= 77 && y >= 90 && y <= 110);
                    bool inRim = (x >= 45 && x <= 82 && y >= 111 && y <= 116);
                    bool inCap = (x >= 48 && x <= 79 && y >= 117 && y <= 124);

                    if (inVialBody || inNeck || inRim)
                    {
                        bool isBorder = false;
                        if (inVialBody && dist >= r - 4f) isBorder = true;
                        if (inNeck && (x <= 53 || x >= 74)) isBorder = true;
                        if (inRim && (y >= 113 || x <= 48 || x >= 79)) isBorder = true;

                        if (isBorder)
                        {
                            px = glass;
                        }
                        else
                        {
                            if (y <= 75 && inVialBody)
                            {
                                px = ruby;
                                if (dx > 10f || dy < -15f) px = shadowRuby;
                                if (Mathf.Abs(dx - 15f) < 4f && Mathf.Abs(dy - 10f) < 4f) px = Color.white;
                            }
                            else
                            {
                                px = emptyCavity;
                            }
                        }
                    }
                    else if (inCap)
                    {
                        px = capColor;
                        if (dx > 5f) px = capColor * 0.7f;
                    }

                    if (inVialBody && dx < -10f && dy > 10f && dist >= r - 15f && dist <= r - 5f)
                    {
                        px = Color.white;
                    }

                    tex.SetPixel(x, y, px);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateChestSprite(float pixelsPerUnit = 32f)
        {
            var key = "chest";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 128f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color wood = new Color(0.48f, 0.29f, 0.15f);
            Color darkWood = new Color(0.3f, 0.18f, 0.09f);
            Color iron = new Color(0.22f, 0.22f, 0.26f);
            Color gold = new Color(0.95f, 0.75f, 0.15f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color px = Color.clear;
                    // Box bounds x: 16 to 111, y: 16 to 111
                    if (x >= 16 && x <= 111 && y >= 16 && y <= 111)
                    {
                        px = wood;
                        
                        // Iron bands on borders
                        if (x <= 28 || x >= 99 || y <= 28 || y >= 99 || (y >= 60 && y <= 68))
                        {
                            px = iron;
                        }
                        // Lock in center (y: 52 to 76, x: 52 to 76)
                        if (x >= 52 && x <= 76 && y >= 52 && y <= 76)
                        {
                            px = gold;
                            float kdx = x - 64f;
                            float kdy = y - 62f;
                            if (kdx * kdx + kdy * kdy <= 16f || (Mathf.Abs(kdx) <= 2.5f && kdy <= 0f && kdy >= -8f))
                            {
                                px = Color.black;
                            }
                        }
                    }

                    tex.SetPixel(x, y, px);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateCauldronSprite(float pixelsPerUnit = 32f)
        {
            var key = "cauldron";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 128f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color iron = new Color(0.12f, 0.12f, 0.15f);
            Color darkIron = new Color(0.06f, 0.06f, 0.08f);
            Color trim = new Color(0.35f, 0.35f, 0.4f);

            float cx = 63.5f;
            float cy = 50f;
            float radius = 45f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color px = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;

                    bool inBody = (dx * dx + dy * dy <= radius * radius && y < 80);
                    
                    bool inLeftFoot = (x >= 26 && x <= 36 && y >= 5 && y <= 15);
                    bool inRightFoot = (x >= 91 && x <= 101 && y >= 5 && y <= 15);

                    bool inRim = (x >= 22 && x <= 105 && y >= 78 && y <= 86);

                    if (inBody || inLeftFoot || inRightFoot || inRim)
                    {
                        px = iron;
                        if (dx > 10f || dy < -10f)
                            px = darkIron;
                        
                        if (inRim)
                            px = trim;
                    }

                    if (y >= 50 && y <= 66)
                    {
                        float distL = Mathf.Abs(Mathf.Abs(dx) - radius);
                        if (distL <= 6f)
                        {
                            px = trim;
                        }
                    }

                    tex.SetPixel(x, y, px);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreatePortalSprite(float pixelsPerUnit = 32f)
        {
            var key = "portal";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 128f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            float cx = 63.5f;
            float cy = 63.5f;
            float radius = 58f;

            Color voidColor = new Color(0.08f, 0.05f, 0.12f);
            Color spiral1 = new Color(0.55f, 0.2f, 0.85f);
            Color spiral2 = new Color(1f, 0.45f, 0.8f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color px = Color.clear;
                    float dx = x - cx;
                    float dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist <= radius)
                    {
                        float angle = Mathf.Atan2(dy, dx);
                        float spiralVal = Mathf.Sin(dist * 0.2f - angle * 3f);
                        
                        float edgeFade = Mathf.Clamp01((radius - dist) * 0.2f);
                        
                        if (spiralVal > 0.4f)
                        {
                            px = Color.Lerp(spiral1, spiral2, (radius - dist) / radius);
                        }
                        else if (spiralVal > -0.2f)
                        {
                            px = voidColor * 1.5f;
                        }
                        else
                        {
                            px = voidColor;
                        }
                        
                        px.a *= edgeFade;
                    }

                    tex.SetPixel(x, y, px);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateBoxSprite(float pixelsPerUnit = 32f)
        {
            var key = "box";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            int size = 128;
            pixelsPerUnit = 128f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color wood = new Color(0.6f, 0.4f, 0.25f);
            Color darkWood = new Color(0.4f, 0.25f, 0.15f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color px = Color.clear;
                    // Box bounds x: 16 to 111, y: 16 to 111
                    if (x >= 16 && x <= 111 && y >= 16 && y <= 111)
                    {
                        px = wood;
                        float distCross1 = Mathf.Abs(x - y);
                        float distCross2 = Mathf.Abs(x - (127 - y));
                        if (distCross1 <= 8f || distCross2 <= 8f || x <= 26 || x >= 101 || y <= 26 || y >= 101)
                        {
                            px = darkWood;
                        }
                    }
                    tex.SetPixel(x, y, px);
                }
            }

            var finalTex = AddOutline(tex, Color.black);
            finalTex.Apply();

            var sprite = CreateSprite(finalTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite CreateDiamondSprite(Color borderCol, Color fillCol, int size = 128, float pixelsPerUnit = 128f)
        {
            var key = $"diamond_{borderCol.r:F3}_{borderCol.g:F3}_{borderCol.b:F3}_{fillCol.r:F3}_{fillCol.g:F3}_{fillCol.b:F3}_{fillCol.a:F3}";
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var cx = (size - 1) * 0.5f;
            var cy = (size - 1) * 0.5f;
            var radius = size * 0.45f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x - cx);
                    float dy = Mathf.Abs(y - cy);
                    float dist = dx + dy;

                    Color px = Color.clear;
                    // Soft anti-alias edge for diamond shape
                    if (dist <= radius)
                    {
                        float edgeFade = Mathf.Clamp01((radius - dist) * 1.5f);
                        if (dist >= radius - 6f)
                        {
                            px = borderCol;
                        }
                        else
                        {
                            px = fillCol;
                        }
                        px.a *= edgeFade;
                    }
                    tex.SetPixel(x, y, px);
                }
            }

            tex.Apply();
            var sprite = CreateSprite(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        private static Texture2D AddOutline(Texture2D source, Color outlineColor)
        {
            int w = source.width;
            int h = source.height;
            bool hasMips = source.mipmapCount > 1;
            var result = new Texture2D(w, h, TextureFormat.RGBA32, hasMips)
            {
                filterMode = source.filterMode,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = source.GetPixels();
            var outPixels = new Color[pixels.Length];

            for (int i = 0; i < pixels.Length; i++)
                outPixels[i] = pixels[i];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = x + y * w;
                    if (pixels[idx].a > 0.05f)
                    {
                        // Check neighbors
                        bool edge = false;
                        if (x == 0 || x == w - 1 || y == 0 || y == h - 1)
                        {
                            edge = true;
                        }
                        else
                        {
                            if (pixels[(x + 1) + y * w].a <= 0.05f ||
                                pixels[(x - 1) + y * w].a <= 0.05f ||
                                pixels[x + (y + 1) * w].a <= 0.05f ||
                                pixels[x + (y - 1) * w].a <= 0.05f)
                            {
                                edge = true;
                            }
                        }

                        if (edge)
                        {
                            outPixels[idx] = outlineColor;
                        }
                    }
                }
            }

            result.SetPixels(outPixels);
            return result;
        }
    }
}
