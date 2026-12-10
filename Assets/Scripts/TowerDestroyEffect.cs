using System.Collections;
using UnityEngine;

public class TowerDestroyEffect : MonoBehaviour {
    [Header("Розмір вибуху")]
    public float explosionRadius = 1.8f;

    [Header("Частинки")]
    public int fireCount = 34;
    public int debrisCount = 40;
    public int sparkCount = 50;
    public int smokeCount = 16;
    public Color debrisColor = new Color(0.5f, 0.45f, 0.4f, 1f);
    public Color flashColor = new Color(1f, 0.95f, 0.75f, 1f);
    public Color ringColor = new Color(1f, 0.6f, 0.2f, 0.9f);

    [Header("Вторинні вибухи")]
    public int secondaryBlasts = 3;
    public float secondaryDelay = 0.1f;

    [Header("Тліючі руїни")]
    public float smolderTime = 5f;

    [Header("Тряска камери")]
    public float cameraShake = 0.2f;
    public float shakeTime = 0.35f;

    [Header("Відображення")]
    public int sortingOrder = 4000;

    Damageable damageable;
    Camera cam;
    SpriteRenderer flash, ring;
    Vector3 fxPos, shakeOffset;
    float fxT, shakeT;
    bool triggered;
    bool sawPositiveHp;

    void Awake() {
        cam = Camera.main;
        damageable = GetComponentInParent<Damageable>();
        if (damageable != null) damageable.OnDied += OnDied;
    }

    void Start() {
        if (damageable == null) {
            PlayDestroyEffect();
        } else if (damageable.Hp > 0f) {
            sawPositiveHp = true;
        }
    }

    void OnDestroy() {
        if (damageable != null) damageable.OnDied -= OnDied;
        if (cam) cam.transform.position -= shakeOffset;
    }

    void OnDied(Damageable d) { PlayDestroyEffect(); }

    void Update() {
        if (!triggered) {
            if (damageable != null) {
                if (damageable.Hp > 0f) sawPositiveHp = true;
                else if (sawPositiveHp) PlayDestroyEffect();
            }
            return;
        }

        fxT += Time.deltaTime;

        if (flash) {
            float ft = Mathf.Clamp01(fxT / 0.2f);
            float dia = 2f * explosionRadius * Mathf.Lerp(0.3f, 1.15f, 1f - (1f - ft) * (1f - ft));
            flash.transform.localScale = Vector3.one * dia;
            Color c = flashColor; c.a = 1f - ft;
            flash.color = c;
            if (ft >= 1f) Destroy(flash.gameObject);
        }

        if (ring) {
            float rt = Mathf.Clamp01(fxT / 0.5f);
            float dia = (2f * explosionRadius / 0.82f) * Mathf.Lerp(0.15f, 1f, 1f - (1f - rt) * (1f - rt));
            ring.transform.localScale = Vector3.one * dia;
            Color c = ringColor; c.a = ringColor.a * (1f - rt);
            ring.color = c;
            if (rt >= 1f) Destroy(ring.gameObject);
        }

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

    public void PlayDestroyEffect() {
        if (triggered) return;
        triggered = true;

        fxPos = transform.position;
        fxPos.z = 0f;
        float k = explosionRadius / 1.8f;

        flash = SpellFx.NewSprite("TowerFlash", null, SpellFx.SoftSprite(), flashColor, sortingOrder + 5);
        flash.transform.position = fxPos;
        flash.transform.localScale = Vector3.zero;

        ring = SpellFx.NewSprite("TowerRing", null, SpellFx.RingSprite(), ringColor, sortingOrder + 4);
        ring.transform.position = fxPos;
        ring.transform.localScale = Vector3.zero;

        MainBlast(fxPos, k);
        StartCoroutine(SecondaryBlasts(k));
        Smolder(k);
        shakeT = shakeTime;

        if (damageable == null) Destroy(gameObject, smolderTime + 3f);
    }

    void MainBlast(Vector3 pos, float k) {
        Burst("Smoke", pos, SpellFx.SoftMat(), sortingOrder, Mathf.RoundToInt(smokeCount * k),
            life: new Vector2(1.2f, 2f), speed: new Vector2(0.3f, 1.2f) * k, size: new Vector2(0.9f, 1.6f) * k,
            c1: new Color(0.12f, 0.1f, 0.09f, 0.7f), c2: new Color(0.28f, 0.24f, 0.2f, 0.6f),
            over: SpellFx.Grad(new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0.6f), new Color(1, 1, 1, 0f)),
            radius: explosionRadius * 0.4f, sizeStart: 0.6f, sizeEnd: 1.5f, dampen: 0f);

        Burst("Fire", pos, SpellFx.SoftMat(), sortingOrder + 1, Mathf.RoundToInt(fireCount * k),
            life: new Vector2(0.3f, 0.7f), speed: new Vector2(1.5f, 4.2f) * k, size: new Vector2(0.5f, 1.1f) * k,
            c1: new Color(1f, 0.85f, 0.3f, 1f), c2: new Color(1f, 0.4f, 0.05f, 1f),
            over: SpellFx.Grad(new Color(1f, 0.95f, 0.6f, 1f), new Color(1f, 0.5f, 0.1f, 0.9f), new Color(0.3f, 0.05f, 0f, 0f)),
            radius: 0.3f * k, sizeStart: 1f, sizeEnd: 0.2f, dampen: 0f);

        Color d2 = new Color(debrisColor.r * 0.6f, debrisColor.g * 0.6f, debrisColor.b * 0.6f, 1f);
        Burst("Debris", pos, SpellFx.DotMat(), sortingOrder + 2, Mathf.RoundToInt(debrisCount * k),
            life: new Vector2(0.6f, 1.2f), speed: new Vector2(2f, 6.5f) * k, size: new Vector2(0.07f, 0.16f),
            c1: debrisColor, c2: d2,
            over: SpellFx.Grad(new Color(1, 1, 1, 1f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f)),
            radius: 0.3f * k, sizeStart: 1f, sizeEnd: 0.6f, dampen: 0.08f);

        Burst("Sparks", pos, SpellFx.DotMat(), sortingOrder + 3, Mathf.RoundToInt(sparkCount * k),
            life: new Vector2(0.5f, 1.2f), speed: new Vector2(3f, 9f) * k, size: new Vector2(0.04f, 0.09f),
            c1: new Color(1f, 0.95f, 0.5f, 1f), c2: new Color(1f, 0.5f, 0.1f, 1f),
            over: SpellFx.Grad(new Color(1f, 1f, 0.8f, 1f), new Color(1f, 0.55f, 0.1f, 1f), new Color(1f, 0.3f, 0f, 0f)),
            radius: 0.2f * k, sizeStart: 1f, sizeEnd: 0.3f, dampen: 0.1f);
    }

    IEnumerator SecondaryBlasts(float k) {
        for (int i = 0; i < secondaryBlasts; i++) {
            yield return new WaitForSeconds(secondaryDelay + Random.Range(0f, 0.12f));
            Vector3 p = fxPos + (Vector3)(Random.insideUnitCircle * explosionRadius * 0.6f);

            Burst("MiniFire", p, SpellFx.SoftMat(), sortingOrder + 1, 12,
                life: new Vector2(0.25f, 0.5f), speed: new Vector2(0.8f, 2.2f) * k, size: new Vector2(0.3f, 0.6f) * k,
                c1: new Color(1f, 0.85f, 0.3f, 1f), c2: new Color(1f, 0.4f, 0.05f, 1f),
                over: SpellFx.Grad(new Color(1f, 0.95f, 0.6f, 1f), new Color(1f, 0.5f, 0.1f, 0.9f), new Color(0.3f, 0.05f, 0f, 0f)),
                radius: 0.15f, sizeStart: 1f, sizeEnd: 0.2f, dampen: 0f);

            Burst("MiniSparks", p, SpellFx.DotMat(), sortingOrder + 3, 14,
                life: new Vector2(0.4f, 0.9f), speed: new Vector2(2f, 6f) * k, size: new Vector2(0.04f, 0.08f),
                c1: new Color(1f, 0.95f, 0.5f, 1f), c2: new Color(1f, 0.5f, 0.1f, 1f),
                over: SpellFx.Grad(new Color(1f, 1f, 0.8f, 1f), new Color(1f, 0.55f, 0.1f, 1f), new Color(1f, 0.3f, 0f, 0f)),
                radius: 0.1f, sizeStart: 1f, sizeEnd: 0.3f, dampen: 0.1f);
        }
    }

    void Smolder(float k) {
        var s = SpellFx.NewPS("Smolder", null, SpellFx.SoftMat(), sortingOrder);
        s.transform.position = fxPos;
        var m = s.main;
        m.loop = false; m.playOnAwake = false; m.duration = smolderTime;
        m.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2f);
        m.startSpeed = 0f;
        m.startSize = new ParticleSystem.MinMaxCurve(0.5f * k, 0.9f * k);
        m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.15f, 0.12f, 0.1f, 0.4f), new Color(0.3f, 0.26f, 0.22f, 0.3f));
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        var v = s.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
        v.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
        v.y = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
        v.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var e = s.emission; e.rateOverTime = 6f;
        var sh = s.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = explosionRadius * 0.35f;
        var c = s.colorOverLifetime; c.enabled = true;
        c.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));
        var z = s.sizeOverLifetime; z.enabled = true;
        z.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.5f));
        s.Play();
        Destroy(s.gameObject, smolderTime + 2.5f);

        var em = SpellFx.NewPS("Embers", null, SpellFx.DotMat(), sortingOrder + 3);
        em.transform.position = fxPos;
        var m2 = em.main;
        m2.loop = false; m2.playOnAwake = false; m2.duration = smolderTime;
        m2.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.6f);
        m2.startSpeed = 0f;
        m2.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.07f);
        m2.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.6f, 0.15f, 1f), new Color(1f, 0.35f, 0.05f, 1f));
        m2.simulationSpace = ParticleSystemSimulationSpace.World;
        var v2 = em.velocityOverLifetime; v2.enabled = true; v2.space = ParticleSystemSimulationSpace.World;
        v2.x = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
        v2.y = new ParticleSystem.MinMaxCurve(0.5f, 1.2f);
        v2.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var e2 = em.emission; e2.rateOverTime = 5f;
        var sh2 = em.shape; sh2.shapeType = ParticleSystemShapeType.Circle; sh2.radius = explosionRadius * 0.4f;
        var c2 = em.colorOverLifetime; c2.enabled = true;
        c2.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));
        em.Play();
        Destroy(em.gameObject, smolderTime + 2f);
    }

    void Burst(string name, Vector3 pos, Material mat, int order, int count,
               Vector2 life, Vector2 speed, Vector2 size, Color c1, Color c2, Gradient over,
               float radius, float sizeStart, float sizeEnd, float dampen) {
        var ps = SpellFx.NewPS(name, null, mat, order);
        ps.transform.position = pos;

        var m = ps.main;
        m.loop = false; m.playOnAwake = false; m.duration = 0.3f;
        m.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y);
        m.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
        m.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
        m.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
        m.simulationSpace = ParticleSystemSimulationSpace.World;

        var e = ps.emission;
        e.rateOverTime = 0f;
        e.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Max(1, count)) });

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Circle;
        sh.radius = radius;

        var c = ps.colorOverLifetime; c.enabled = true; c.color = over;
        var z = ps.sizeOverLifetime; z.enabled = true;
        z.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, sizeStart, 1f, sizeEnd));

        if (dampen > 0f) {
            var lim = ps.limitVelocityOverLifetime;
            lim.enabled = true; lim.limit = 1f; lim.dampen = dampen;
        }

        ps.Play();
        Destroy(ps.gameObject, life.y + 0.6f);
    }
}