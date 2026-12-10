using UnityEngine;

public class AreaSpell : MonoBehaviour {
    public float radius = 2.5f;
    public float amount = 150f;
    public bool isHeal = false;
    public float lifeTime = 0.8f;

    void Start() {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (var hit in hits) {
            var target = hit.GetComponent<Damageable>();
            if (target != null && target.IsAlive) {
                if (isHeal) target.Heal(amount);
                else target.TakeDamage(amount);
            }
        }
        Destroy(gameObject, lifeTime);
    }
}