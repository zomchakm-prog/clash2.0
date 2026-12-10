using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Одна кнопка-карта в нижній панелі.
public class CardButtonUI : MonoBehaviour {
    public Button button;
    public Image icon;
    public TMP_Text costText;
    public TMP_Text nameText;
    public GameObject selectedFrame;
    public CanvasGroup group;

    [Header("Візуальний відгук при виборі")]
    public float selectedOffsetY = 12f;

    Vector2 _baseAnchoredPos;
    RectTransform _rect;
    bool _initialized;

    void Awake() {
        InitComponents();
    }

    void Reset() {
        InitComponents();
    }

    void InitComponents() {
        if (_initialized) return;
        _initialized = true;

        _rect = GetComponent<RectTransform>();
        if (_rect != null)
            _baseAnchoredPos = _rect.anchoredPosition;

        if (button == null)
            button = GetComponent<Button>();

        if (group == null)
            group = GetComponent<CanvasGroup>();

        if (button != null) {
            var nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
        }
    }

    public void Refresh(CardData card, bool affordable, bool selected) {
        if (!_initialized) InitComponents();
        if (card == null) return;

        if (icon) icon.sprite = card.icon;
        if (costText) costText.text = card.cost.ToString();
        if (nameText) nameText.text = card.cardName;
        if (selectedFrame) selectedFrame.SetActive(selected);

        if (group) {
            group.alpha = affordable ? 1f : 0.45f; // затемнена, якщо не вистачає енергії
            group.interactable = affordable;
        }

        if (_rect != null) {
            float targetY = _baseAnchoredPos.y + (selected ? selectedOffsetY : 0f);
            _rect.anchoredPosition = new Vector2(_baseAnchoredPos.x, targetY);
        }
    }
}