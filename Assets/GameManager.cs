using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int coinCount = 0;
    public int totalCoins = 0;
    public int correctAnswers = 0;
    public int totalQuestions = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddCoin()
    {
        coinCount++;
    }

    public void AddCorrectAnswer()
    {
        correctAnswers++;
    }

    public void AddQuestion()
    {
        totalQuestions++;
    }

    public void ShowResults()
    {
        ResultsUI.instance.Show(coinCount, totalCoins, correctAnswers, totalQuestions);
    }
}