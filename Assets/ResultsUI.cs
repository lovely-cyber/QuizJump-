using UnityEngine;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    public static ResultsUI instance;

    private GameObject resultsPanel;
    private TextMeshProUGUI resultsText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        resultsPanel = GameObject.Find("ResultsPanel");
        resultsText = GameObject.Find("ResultsText").GetComponent<TextMeshProUGUI>();
        resultsPanel.SetActive(false);
    }

    public void Show(int coins, int totalCoins, int correct, int totalQ)
    {
        resultsPanel.SetActive(true);
        Time.timeScale = 0f;

        string allCoins = coins == totalCoins ? "YA! Semua apel terkumpul!" : "Belum, " + coins + " dari " + totalCoins + " apel";
        string allCorrect = correct == totalQ ? "YA! Semua jawaban benar!" : "Belum, " + correct + " dari " + totalQ + " jawaban benar";

        resultsText.text =
            "FINISH!\n\n" +
            "Apel: " + coins + " / " + totalCoins + "\n" +
            "Jawaban Benar: " + correct + " / " + totalQ + "\n\n" +
            "Semua Apel? " + allCoins + "\n" +
            "Semua Benar? " + allCorrect;
    }
}