using UnityEngine;

// Смужка HP над юнітом/спорудою. Малюється кодом — окремі спрайти не потрібні.
[RequireComponent(typeof(Damageable))]
public class HealthBar : MonoBehaviour {
    public Vector3 offset = new Vector3(0f, 0.9f, 0f);
    public float width = 1f;
    public float height = 0.12f;
    public bool hideWhenFull = true;
    public Color playerColor = new Color(0.25f, 0.65f, 1f);
    public Color enemyColor = new Color(1f, 0.3f, 0.3f);

    Damageable target;
    Transform root, fill;
    static Sprite whiteSprite;

    static Sprite White() {
        if (!whiteSprite) {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        return whiteSprite;
    }

    SpriteRenderer Make(string n, Color c, int order) {
        var go = new GameObject(n);
        go.transform.SetParent(root, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = White();
        sr.color = c;
        sr.sortingOrder = order;
        return sr;
    }

    void Start() {
        target = GetComponent<Damageable>();
        root = new GameObject("HealthBar_" + name).transform;

        var bg = Make("BG", new Color(0, 0, 0, 0.65f), 5000);
        bg.transform.localScale = new Vector3(width + 0.05f, height + 0.05f, 1f);

        var f = Make("Fill", target.team == Team.Player ? playerColor : enemyColor, 5001);
        fill = f.transform;

        if (target != null)
            target.OnDied += HandleTargetDied;
    }

    void HandleTargetDied(Damageable _) {
        if (root != null)
            root.gameObject.SetActive(false);
    }

    void LateUpdate() {
        if (target == null || root == null) return;

        if (!target.IsAlive || !target.gameObject.activeInHierarchy) {
            root.gameObject.SetActive(false);
            return;
        }

        float frac = target.maxHp > 0 ? Mathf.Clamp01(target.Hp / target.maxHp) : 0f;
        root.position = target.transform.position + offset;
        fill.localScale = new Vector3(width * frac, height, 1f);
        fill.localPosition = new Vector3(-width * (1f - frac) / 2f, 0f, 0f);
        root.gameObject.SetActive(!(hideWhenFull && frac > 0.999f));
    }

    void OnDestroy() {
        if (target != null)
            target.OnDied -= HandleTargetDied;
        if (root)
            Destroy(root.gameObject);
    }
}