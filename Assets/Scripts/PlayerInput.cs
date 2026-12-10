using UnityEngine;
using UnityEngine.EventSystems;

// Керування гравця: вибрати карту (кнопка або клавіші 1-4) -> клікнути на полі.
public class PlayerInput : MonoBehaviour {
    public TeamController player;
    public Camera cam;
    public GameObject zoneHighlight;
    public AudioClip errorClip;

    public int SelectedIndex { get; private set; } = -1;

    void Start() {
        if (cam == null) cam = Camera.main;
    }

    public void SelectCard(int index) {
        SelectedIndex = SelectedIndex == index ? -1 : index;
    }

    void Update() {
        if (!GameManager.I.IsPlaying) {
            SelectedIndex = -1;
        }

        for (int k = 0; k < CardSystem.HandSize; k++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + k)) SelectCard(k);

        CardData selectedCard = SelectedIndex >= 0 ? player.cards.GetHand(SelectedIndex) : null;
        bool isUnit = selectedCard != null && selectedCard.type == CardType.Unit;

        if (zoneHighlight) {
            zoneHighlight.SetActive(isUnit);
        }

        if (SelectedIndex < 0 || !GameManager.I.IsPlaying) return;

        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()) {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(cam.transform.position.z);
            Vector3 w = cam.ScreenToWorldPoint(mousePos);
            Vector2 spawnPos = new Vector2(w.x, w.y);

            if (Arena.I != null && isUnit && !Arena.I.IsValidSpawn(Team.Player, spawnPos)) {
                AudioManager.Play(errorClip);
                return;
            }

            if (player.TryPlayCard(SelectedIndex, spawnPos)) SelectedIndex = -1;
            else AudioManager.Play(errorClip);
        }
    }
}