using UnityEngine;

// Легкий туман над ареною: повільні м'які хмаринки пливуть полем,
// а над річкою — густіша світла імла. Усе створюється кодом.
// Потребує SpellFx.cs. Вішається на порожній об'єкт "Fog" у позиції 0,0,0.
public class ArenaFog : MonoBehaviour {
    [Header("Область")]
    public bool useArenaBounds = true;              // взяти розмір з об'єкта Arena
    public Vector2 area = new Vector2(13f, 21f);    // якщо вимкнено — розмір вручну

    [Header("Туман над полем")]
    public float density = 3f;                      // скільки хмаринок з'являється за секунду
    public Vector2 puffSize = new Vector2(3f, 6f);
    public Vector2 lifetime = new Vector2(10f, 16f);
    public Vector2 driftSpeed = new Vector2(0.15f, 0.4f);   // швидкість руху вбік
    public Color fogColor = new Color(0.85f, 0.9f, 1f, 0.10f);

    [Header("Імла над річкою")]
    public bool riverMist = true;
    public float riverMistDensity = 3f;
    public Color riverMistColor = new Color(0.8f, 0.95f, 1f, 0.14f);

    [Header("Відображення")]
    public int sortingOrder = 2000;                 // нижче за ефекти заклять (3000+) і смужки HP (5000)

    void Start() {
        float riverY = 0f;
        if (useArenaBounds && Arena.I != null) {
            area = (Arena.I.boundsMax - Arena.I.boundsMin) + new Vector2(2f, 2f);
            riverY = Arena.I.riverY;
        }

        BuildLayer("FieldFog", Vector3.zero, area, density, puffSize, lifetime, driftSpeed, fogColor);

        if (riverMist)
            BuildLayer("RiverMist", new Vector3(0f, riverY, 0f), new Vector2(area.x, 1.4f),
                       riverMistDensity, puffSize * 0.8f, lifetime * 0.7f, driftSpeed * 0.7f, riverMistColor);
    }

    void BuildLayer(string name, Vector3 localPos, Vector2 size, float rate,
                    Vector2 puff, Vector2 life, Vector2 drift, Color color) {
        var ps = SpellFx.NewPS(name, transform, SpellFx.SoftMat(), sortingOrder);
        ps.transform.localPosition = localPos;

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;                        // туман уже є на старті, а не наповзає поступово
        main.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(puff.x, puff.y);
        main.startColor = color;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(size.x, size.y, 0.1f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(drift.x, drift.y);
        vel.y = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var col = ps.colorOverLifetime;             // плавно з'являється і зникає
        col.enabled = true;
        col.color = SpellFx.Grad(new Color(1, 1, 1, 0f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 1f), new Color(1, 1, 1, 0f));

        ps.Play();
    }
}
