using UnityEngine;

// Вогняна куля: летить зверху по діагоналі в точку удару, там — спалах, ударне кільце,
// вогонь, іскри, дим і легка тряска камери. Усе будується кодом, анімації в Animator не потрібні.
public class SpellFireballVisual : MonoBehaviour {
    [Header("Політ")]
    public float flightTime = 0.35f;
    public Vector2 startOffset = new Vector2(-3f, 6f);  // звідки прилітає (відносно точки удару)
    public float rotationOffset = 0f;                   // якщо вогонь "задом наперед" — поставте 180
    public float pulseSpeed = 18f;
    public float pulseAmount = 0.08f;

    [Header("Вибух")]
    public float explosionRadius = 2f;                  // поставте таким самим, як Radius у Card Data
    public int sparkCount = 45;
    public Color flashColor = new Color(1f, 0.95f, 0.7f, 1f);
    public Color ringColor = new Color(1f, 0.55f, 0.15f, 0.9f);
    public float lifeAfterExplosion = 1.8f;

    [Header("Тряска камери")]
    public float cameraShake = 0.12f;
    public float shakeTime = 0.22f;

    [Header("Відображення")]
    public int sortingOrder = 4000;

    SpriteRenderer sr, flash, ring;
    ParticleSystem trail;
    Camera cam;
    Vector3 start, target, baseScale, shakeOffset;
    float flightT, explodeT, shakeT, inv;
    bool exploded;

    void Awake() {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr) sr.sortingOrder = sortingOrder + 3;
        baseScale = transform.localScale;
        cam = Camera.main;

        // Об'єкт створюється в точці удару — запам'ятовуємо її й відсуваємо старт угору-вліво
        target = transform.position;
        start = target + (Vector3)startOffset;
        transform.position = start;

        Vector3 dir = target - start;
        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + rotationOffset;
        transform.rotation = Quaternion.Euler(0f, 0f, ang);

        BuildTrail();
    }

    void BuildTrail() {
        trail = SpellFx.NewPS("Trail", transform, SpellFx.SoftMat(), sortingOrder + 1);
        var main = trail.main;
        main.loop = true;
        main.startLifetime = 0.35f;
        main.startSpeed = 0.2f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.7f, 0.2f, 1f), new Color(1f, 0.3f, 0.05f, 1f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = trail.emission;
        em.rateOverTime = 90f;

        var shape = trail.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.12f;

        var sol = trail.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var col = trail.colorOverLifetime;
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1f, 0.9f, 0.4f, 1f), new Color(1f, 0.45f, 0.1f, 0.8f), new Color(0.4f, 0.05f, 0f, 0f));

        trail.Play();
    }

    void Update() {
        if (!exploded) {
            flightT += Time.deltaTime / Mathf.Max(0.05f, flightTime);
            float e = Mathf.Min(1f, flightT * flightT);      // розганяється до кінця
            transform.position = Vector3.LerpUnclamped(start, target, e);
            transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);
            if (flightT >= 1f) Explode();
            return;
        }

        explodeT += Time.deltaTime;

        // Спалах: швидко росте й гасне
        if (flash) {
            float ft = Mathf.Clamp01(explodeT / 0.18f);
            float dia = 2f * explosionRadius * Mathf.Lerp(0.3f, 1.1f, 1f - (1f - ft) * (1f - ft));
            flash.transform.localScale = Vector3.one * dia * inv;
            Color c = flashColor; c.a = 1f - ft;
            flash.color = c;
        }

        // Ударне кільце
        if (ring) {
            float rt = Mathf.Clamp01(explodeT / 0.4f);
            float finalDia = 2f * explosionRadius / 0.82f;
            float dia = finalDia * Mathf.Lerp(0.15f, 1f, 1f - (1f - rt) * (1f - rt));
            ring.transform.localScale = Vector3.one * dia * inv;
            Color c = ringColor; c.a = ringColor.a * (1f - rt);
            ring.color = c;
        }

        // Тряска камери (додається й знімається різницею, тому камера не "з'їжджає")
        if (shakeT > 0f) {
            shakeT -= Time.deltaTime;
            ApplyShake(shakeT > 0f ? cameraShake * (shakeT / shakeTime) : 0f);
        }
    }

    void ApplyShake(float mag) {
        if (!cam) return;
        Vector3 n = mag > 0f ? (Vector3)(Random.insideUnitCircle * mag) : Vector3.zero;
        cam.transform.position += n - shakeOffset;
        shakeOffset = n;
    }

    void Explode() {
        exploded = true;
        if (sr) sr.enabled = false;
        transform.position = target;
        transform.localScale = baseScale;
        transform.rotation = Quaternion.identity;
        inv = 1f / Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.x));

        var em = trail.emission;
        em.enabled = false;                 // хвіст більше не додається, старий догорає сам

        BuildExplosion();
        shakeT = shakeTime;
        Destroy(gameObject, lifeAfterExplosion);
    }

    void OnDestroy() {
        if (cam) cam.transform.position -= shakeOffset;
    }

    void BuildExplosion() {
        float R = explosionRadius;

        flash = SpellFx.NewSprite("Flash", transform, SpellFx.SoftSprite(), flashColor, sortingOrder + 5);
        flash.transform.localScale = Vector3.zero;
        ring = SpellFx.NewSprite("Ring", transform, SpellFx.RingSprite(), ringColor, sortingOrder + 4);
        ring.transform.localScale = Vector3.zero;

        // Дим (під вогнем)
        var smoke = SpellFx.NewPS("Smoke", transform, SpellFx.SoftMat(), sortingOrder);
        var sm = smoke.main;
        sm.loop = false; sm.playOnAwake = false; sm.duration = 0.3f;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
        sm.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1f);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.7f, 1.2f);
        sm.startColor = new ParticleSystem.MinMaxGradient(new Color(0.15f, 0.12f, 0.1f, 0.6f), new Color(0.3f, 0.25f, 0.2f, 0.5f));
        sm.simulationSpace = ParticleSystemSimulationSpace.World;
        var sme = smoke.emission; sme.rateOverTime = 0f;
        sme.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)10) });
        var smsh = smoke.shape; smsh.shapeType = ParticleSystemShapeType.Circle; smsh.radius = R * 0.35f;
        var smc = smoke.colorOverLifetime; smc.enabled = true;
        smc.color = SpellFx.Grad(new Color(1f, 1f, 1f, 0.8f), new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f));
        var sms = smoke.sizeOverLifetime; sms.enabled = true;
        sms.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));
        smoke.Play();

        // Вогонь
        var fire = SpellFx.NewPS("Fire", transform, SpellFx.SoftMat(), sortingOrder + 1);
        var fm = fire.main;
        fm.loop = false; fm.playOnAwake = false; fm.duration = 0.3f;
        fm.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        fm.startSpeed = new ParticleSystem.MinMaxCurve(R * 0.8f, R * 2.2f);
        fm.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        fm.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.2f, 1f), new Color(1f, 0.35f, 0.05f, 1f));
        fm.simulationSpace = ParticleSystemSimulationSpace.World;
        var fe = fire.emission; fe.rateOverTime = 0f;
        fe.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)30) });
        var fsh = fire.shape; fsh.shapeType = ParticleSystemShapeType.Circle; fsh.radius = 0.15f;
        var fc = fire.colorOverLifetime; fc.enabled = true;
        fc.color = SpellFx.Grad(new Color(1f, 0.95f, 0.5f, 1f), new Color(1f, 0.45f, 0.1f, 0.9f), new Color(0.35f, 0.05f, 0f, 0f));
        var fs = fire.sizeOverLifetime; fs.enabled = true;
        fs.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
        fire.Play();

        // Іскри (маленькі круглі крапки, гальмують після вильоту)
        var sp = SpellFx.NewPS("Sparks", transform, SpellFx.DotMat(), sortingOrder + 2);
        var pm = sp.main;
        pm.loop = false; pm.playOnAwake = false; pm.duration = 0.3f;
        pm.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        pm.startSpeed = new ParticleSystem.MinMaxCurve(R * 1.5f, R * 4f);
        pm.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
        pm.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.5f, 1f), new Color(1f, 0.5f, 0.1f, 1f));
        pm.simulationSpace = ParticleSystemSimulationSpace.World;
        var pe = sp.emission; pe.rateOverTime = 0f;
        pe.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)sparkCount) });
        var psh = sp.shape; psh.shapeType = ParticleSystemShapeType.Circle; psh.radius = 0.1f;
        var plim = sp.limitVelocityOverLifetime; plim.enabled = true; plim.limit = 1f; plim.dampen = 0.12f;
        var pc = sp.colorOverLifetime; pc.enabled = true;
        pc.color = SpellFx.Grad(new Color(1f, 1f, 0.8f, 1f), new Color(1f, 0.55f, 0.1f, 1f), new Color(1f, 0.3f, 0f, 0f));
        sp.Play();
    }
}
