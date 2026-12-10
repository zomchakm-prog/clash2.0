using UnityEngine;

// Снаряд (стріла, магічний постріл). Летить до цілі й завдає шкоди при влучанні.
public class Projectile : MonoBehaviour
{
    public GameObject hitEffect;
    Damageable target;
    float damage, speed;
    Vector3 lastPos;

    public void Launch(Damageable t, float dmg, float spd)
    {
        target = t; damage = dmg; speed = spd;
        lastPos = t.transform.position;
    }

    void Update()
    {
        if (target != null && target.IsAlive) lastPos = target.transform.position;

        Vector3 dir = lastPos - transform.position;
        dir.z = 0;
        float step = speed * Time.deltaTime;
        if (dir.magnitude <= step + 0.05f) { Hit(); return; }

        dir.Normalize();
        transform.position += dir * step;
        transform.right = dir;     // спрайт стріли дивиться вправо (+X)
    }

    void Hit()
    {
        if (target != null && target.IsAlive) target.TakeDamage(damage);
        if (hitEffect) Destroy(Instantiate(hitEffect, transform.position, Quaternion.identity), 2f);
        Destroy(gameObject);
    }
}
