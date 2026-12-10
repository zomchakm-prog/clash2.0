using UnityEngine;

// Сортування спрайтів за Y: хто нижче на екрані — той "ближче" і малюється поверх.
// Повісьте на префаби юнітів (continuous = true) і на башти (continuous = false).
public class YSort : MonoBehaviour
{
    public bool continuous = true;
    SpriteRenderer[] renderers;
    int[] baseOrders;

    void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        baseOrders = new int[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) baseOrders[i] = renderers[i].sortingOrder;
    }

    void LateUpdate()
    {
        int offset = -Mathf.RoundToInt(transform.position.y * 100f);
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i]) renderers[i].sortingOrder = baseOrders[i] + offset;
        if (!continuous) enabled = false;
    }
}
