using UnityEngine;

// Сяйво над річкою: м'яка бірюзова пульсуюча смуга світла, іскорки, що підіймаються від води,
// і легкі світні хмарки. Усе створюється кодом. Потребує SpellFx.cs.
// Вішається на порожній об'єкт "RiverGlow" у позиції 0,0,0 (Scale 1,1,1).
public class RiverGlow : MonoBehaviour {
    [Header("Положення (підігнати під вашу річку)")]
    public bool useArena = true;            // взяти центр і ширину з об'єкта Arena
    public float centerY = 0f;
    public float width = 11f;               // довжина річки по X
    public float riverHeight = 1.6f;        // товщина води — звідси йдуть іскорки

    [Header("Сяйво")]
    public Color glowColor = new Color(0.2f, 0.9f, 1f, 0.28f);
    public float glowHeight = 3.5f;         // наскільки далеко світло розходиться від берегів
    public float pulseSpeed = 1.2f;
    [Range(0f, 0.8f)] public float pulseAmount = 0.3f;

    [Header("Іскорки світла")]
    public float moteRate = 28f;
    public Vector2 moteSize = new Vector2(0.04f, 0.1f);
    public Vector2 moteLifetime = new Vector2(1.5f, 3f);
    public Vector2 moteRise = new Vector2(0.3f, 0.9f);
    public Color moteColorA = new Color(0.4f, 1f, 1f, 1f);
    public Color moteColorB = new Color(0.85f, 1f, 1f, 1f);

    [Header("Світні хмарки")]
    public float puffRate = 4f;
    public Color puffColor = new Color(0.3f, 0.9f, 1f, 0.12f);

    [Header("Відображення")]
    public int sortingOrder = 1900;         // нижче за туман (2000) і ефекти заклять (3000+)

    SpriteRenderer outerGlow, coreGlow;
    Color outerBase, coreBase;

    void Start() {
        if (useArena && Arena.I != null) {
            centerY = Arena.I.riverY;
            width = Arena.I.boundsMax.x - Arena.I.boundsMin.x;
        }

        // Широке слабке сяйво + вужче яскравіше ядро
        outerBase = glowColor;
        coreBase = new Color(Mathf.Min(1f, glowColor.r + 0.2f), Mathf.Min(1f, glowColor.g + 0.1f), glowColor.b, glowColor.a * 1.2f);

        outerGlow = SpellFx.NewSprite("GlowOuter", transform, SpellFx.SoftSprite(), outerBase, sortingOrder);
        outerGlow.transform.localPosition = new Vector3(0f, centerY, 0f);
        outerGlow.transform.localScale = new Vector3(width * 1.15f, glowHeight, 1f);

        coreGlow = SpellFx.NewSprite("GlowCore", transform, SpellFx.SoftSprite(), coreBase, sortingOrder + 1);
        coreGlow.transform.localPosition = new Vector3(0f, centerY, 0f);
        coreGlow.transform.localScale = new Vector3(width * 1.05f, riverHeight * 1.3f, 1f);

        BuildMotes();
        BuildPuffs();
    }

    void Update() {
        // Природне мерехтіння (шум Перліна), а не механічна синусоїда
        float t = Time.time * pulseSpeed;
        SetAlpha(outerGlow, outerBase, 1f + (Mathf.PerlinNoise(t, 0.3f) - 0.5f) * 2f * pulseAmount);
        SetAlpha(coreGlow, coreBase, 1f + (Mathf.PerlinNoise(t * 1.3f, 5.7f) - 0.5f) * 2f * pulseAmount);
    }

    static void SetAlpha(SpriteRenderer sr, Color baseColor, float k) {
        if (!sr) return;
        Color c = baseColor;
        c.a = Mathf.Clamp01(baseColor.a * k);
        sr.color = c;
    }

    void BuildMotes() {
        var ps = SpellFx.NewPS("Motes", transform, SpellFx.DotMat(), sortingOrder + 3);
        ps.transform.localPosition = new Vector3(0f, centerY, 0f);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(moteLifetime.x, moteLifetime.y);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(moteSize.x, moteSize.y);
        main.startColor = new ParticleSystem.MinMaxGradient(moteColorA, moteColorB);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = moteRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width * 0.95f, riverHeight, 0.1f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
        vel.y = new ParticleSystem.MinMaxCurve(moteRise.x, moteRise.y);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.3f));

        ps.Play();
    }

    void BuildPuffs() {
        var ps = SpellFx.NewPS("GlowPuffs", transform, SpellFx.SoftMat(), sortingOrder + 2);
        ps.transform.localPosition = new Vector3(0f, centerY, 0f);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 5f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(1f, 2f);
        main.startColor = puffColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = puffRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width * 0.9f, riverHeight, 0.1f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
        vel.y = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));

        ps.Play();
    }

    // Рамка в Scene (виберіть об'єкт): підженіть Width / River Height / Center Y під вашу воду
    void OnDrawGizmosSelected() {
        float cy = centerY, w = width;
        if (useArena && Arena.I != null) { cy = Arena.I.riverY; w = Arena.I.boundsMax.x - Arena.I.boundsMin.x; }
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(new Vector3(0f, cy, 0f), new Vector3(w, riverHeight, 0.1f));
        Gizmos.color = new Color(0f, 1f, 1f, 0.35f);
        Gizmos.DrawWireCube(new Vector3(0f, cy, 0f), new Vector3(w * 1.15f, glowHeight, 0.1f));
    }
}
