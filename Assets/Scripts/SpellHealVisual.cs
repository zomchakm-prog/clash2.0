using UnityEngine;

// Лікування: кільце з рунами стоїть нерухомо, а навколо нього багато
// маленьких КРУГЛИХ крапочок світла піднімаються вгору. Усе будується кодом.
public class SpellHealVisual : MonoBehaviour {
    [Header("Крапочки")]
    public float areaRadius = 1.6f;                         // поставте приблизно як радіус кільця
    public float emitRate = 90f;                            // скільки крапочок на секунду
    public Vector2 dotSize = new Vector2(0.04f, 0.1f);
    public Vector2 dotLifetime = new Vector2(0.8f, 1.4f);
    public Vector2 riseSpeed = new Vector2(0.8f, 2.2f);
    public float sway = 0.3f;                               // легке хитання вбік
    public Color colorA = new Color(0.55f, 1f, 0.7f, 1f);
    public Color colorB = new Color(0.9f, 1f, 0.95f, 1f);

    [Header("М'яке світло, що піднімається")]
    public float lightRate = 8f;
    public Color lightColor = new Color(0.3f, 1f, 0.6f, 0.22f);

    [Header("Кільце")]
    public float appearDuration = 0.3f;
    public float spinSpeed = 0f;
    public float duration = 2.4f;                           // загальний час ефекту (менше 3 с)
    public float fadeOutTime = 0.6f;
    public int sortingOrder = 3000;

    SpriteRenderer sr;
    Transform ringT;
    Vector3 baseScale;
    ParticleSystem dots, lightPs;
    float life;
    bool stopped;

    void Awake() {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr) { sr.sortingOrder = sortingOrder; ringT = sr.transform; }
        baseScale = transform.localScale;
        transform.localScale = baseScale * 0.2f;

        BuildDots();
        BuildLight();
        Destroy(gameObject, duration + 0.4f);
    }

    void BuildDots() {
        dots = SpellFx.NewPS("Dots", transform, SpellFx.DotMat(), sortingOrder + 2);
        var main = dots.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(dotLifetime.x, dotLifetime.y);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(dotSize.x, dotSize.y);
        main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var vel = dots.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-sway, sway);
        vel.y = new ParticleSystem.MinMaxCurve(riseSpeed.x, riseSpeed.y);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var col = dots.colorOverLifetime;
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));

        var sol = dots.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.4f));

        var em = dots.emission;
        em.rateOverTime = emitRate;

        var shape = dots.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = areaRadius;

        dots.Play();
    }

    void BuildLight() {
        lightPs = SpellFx.NewPS("Light", transform, SpellFx.SoftMat(), sortingOrder + 1);
        var main = lightPs.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.6f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startColor = lightColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var vel = lightPs.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        vel.y = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var col = lightPs.colorOverLifetime;
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));

        var em = lightPs.emission;
        em.rateOverTime = lightRate;

        var shape = lightPs.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = areaRadius * 0.8f;

        lightPs.Play();
    }

    void Update() {
        life += Time.deltaTime;

        if (life < appearDuration) {
            float t = Mathf.Clamp01(life / Mathf.Max(0.01f, appearDuration));
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            transform.localScale = Vector3.LerpUnclamped(baseScale * 0.2f, baseScale, ease);
        } else transform.localScale = baseScale;

        if (ringT && Mathf.Abs(spinSpeed) > 0.0001f) {
            ringT.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }

        // За ~1 с до кінця крапочки перестають з'являтися, наприкінці кільце гасне
        if (!stopped && life >= duration - 1f) {
            stopped = true;
            var e1 = dots.emission; e1.enabled = false;
            var e2 = lightPs.emission; e2.enabled = false;
        }

        float fadeStart = duration - fadeOutTime;
        if (sr && life > fadeStart) {
            Color c = sr.color;
            c.a = Mathf.Clamp01(1f - (life - fadeStart) / Mathf.Max(0.01f, fadeOutTime));
            sr.color = c;
        }
    }
}