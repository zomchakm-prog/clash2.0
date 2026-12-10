using UnityEngine;

// Спільні заготовки для ефектів заклять: круглі текстури (замість квадратів!),
// матеріали та створення частинок. Нічого налаштовувати не треба.
public static class SpellFx {
    static Texture2D softTex, dotTex, ringTex;
    static Sprite softSprite, ringSprite;
    static Material softMat, dotMat, spriteMat;

    static float Smooth(float e0, float e1, float x) {
        float t = Mathf.Clamp01((x - e0) / (e1 - e0));
        return t * t * (3f - 2f * t);
    }

    // Малює круглу текстуру кодом. d = відстань від центру (0 у центрі, 1 на краю).
    static Texture2D Build(int size, System.Func<float, float> alphaByDist) {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++) {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (size / 2f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alphaByDist(d))));
            }
        tex.Apply();
        return tex;
    }

    public static Texture2D Soft()   // м'яке світіння
    { if (!softTex) softTex = Build(64, d => 1f - Smooth(0f, 1f, d)); return softTex; }

    public static Texture2D Dot()    // чітка кругла крапочка
    { if (!dotTex) dotTex = Build(32, d => 1f - Smooth(0.55f, 1f, d)); return dotTex; }

    public static Texture2D Ring()   // тонке кільце
    { if (!ringTex) ringTex = Build(128, d => Smooth(0f, 1f, 1f - Mathf.Abs(d - 0.82f) / 0.14f)); return ringTex; }

    static Sprite MakeSprite(Texture2D t) =>
        Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);

    public static Sprite SoftSprite() { if (!softSprite) softSprite = MakeSprite(Soft()); return softSprite; }
    public static Sprite RingSprite() { if (!ringSprite) ringSprite = MakeSprite(Ring()); return ringSprite; }

    static Material MakeMat(Texture2D t) {
        var m = new Material(Shader.Find("Sprites/Default"));
        if (t) m.mainTexture = t;
        return m;
    }

    public static Material SoftMat() { if (!softMat) softMat = MakeMat(Soft()); return softMat; }
    public static Material DotMat() { if (!dotMat) dotMat = MakeMat(Dot()); return dotMat; }
    static Material SpriteMat() { if (!spriteMat) spriteMat = MakeMat(null); return spriteMat; }

    // Створює систему частинок. Вона одразу зупинена — спочатку налаштовуємо, потім .Play()
    public static ParticleSystem NewPS(string name, Transform parent, Material mat, int order) {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.sortingOrder = order;
        return ps;
    }

    public static SpriteRenderer NewSprite(string name, Transform parent, Sprite s, Color c, int order) {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.color = c;
        sr.sortingOrder = order;
        sr.sharedMaterial = SpriteMat();
        return sr;
    }

    // Градієнт із рівномірно розставлених кольорів (альфа береться з кольору)
    public static Gradient Grad(params Color[] colors) {
        int n = colors.Length;
        var ck = new GradientColorKey[n];
        var ak = new GradientAlphaKey[n];
        for (int i = 0; i < n; i++) {
            float t = n == 1 ? 0f : (float)i / (n - 1);
            ck[i] = new GradientColorKey(colors[i], t);
            ak[i] = new GradientAlphaKey(colors[i].a, t);
        }
        var g = new Gradient();
        g.SetKeys(ck, ak);
        return g;
    }
}
