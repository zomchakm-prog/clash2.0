using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD: таймер, енергія, 4 карти, наступна карта, екран результату.
public class UIManager : MonoBehaviour
{
    public TeamController player;
    public PlayerInput input;

    [Header("HUD")]
    public TMP_Text timerText;
    public TMP_Text energyText;
    public TMP_Text doubleEnergyText;       // напис "x2 ENERGY" (необов'язково)
    public Image energyFill;                // Image -> Image Type = Filled, Horizontal
    public CardButtonUI[] cardButtons;      // 4 штуки
    public Image nextCardIcon;

    [Header("Result")]
    public GameObject resultPanel;
    public TMP_Text resultText;
    public Button restartButton;
    public Color victoryColor = new Color(1f, 0.85f, 0.2f);
    public Color defeatColor = new Color(1f, 0.3f, 0.3f);
    public Color drawColor = Color.white;

    void Start()
    {
        resultPanel.SetActive(false);
        restartButton.onClick.AddListener(() => GameManager.I.Restart());

        for (int i = 0; i < cardButtons.Length; i++)
        {
            int idx = i;
            cardButtons[i].button.onClick.AddListener(() => input.SelectCard(idx));
        }
        GameManager.I.OnMatchEnded += ShowResult;
    }

    void Update()
    {
        var gm = GameManager.I;

        int sec = Mathf.CeilToInt(gm.TimeLeft);
        timerText.text = $"{sec / 60}:{sec % 60:00}";
        timerText.color = gm.IsLastMinute ? Color.red : Color.white;
        if (doubleEnergyText) doubleEnergyText.gameObject.SetActive(gm.IsLastMinute && gm.IsPlaying);

        var e = player.energy;
        energyFill.fillAmount = e.Energy / e.maxEnergy;
        energyText.text = Mathf.FloorToInt(e.Energy).ToString();

        for (int i = 0; i < cardButtons.Length; i++)
        {
            var c = player.cards.GetHand(i);
            cardButtons[i].Refresh(c, c != null && e.CanSpend(c.cost), input.SelectedIndex == i);
        }

        var next = player.cards.NextCard;
        if (nextCardIcon && next != null) nextCardIcon.sprite = next.icon;
    }

    void ShowResult(GameManager.MatchResult r)
    {
        resultPanel.SetActive(true);
        switch (r)
        {
            case GameManager.MatchResult.Victory: resultText.text = "VICTORY"; resultText.color = victoryColor; break;
            case GameManager.MatchResult.Defeat:  resultText.text = "DEFEAT";  resultText.color = defeatColor;  break;
            default:                              resultText.text = "DRAW";    resultText.color = drawColor;    break;
        }
    }
}
