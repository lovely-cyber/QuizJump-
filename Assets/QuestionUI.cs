using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class QuestionUI : MonoBehaviour
{
    public static QuestionUI instance;

    private GameObject questionPanel;
    private TextMeshProUGUI questionText;
    private Button[] answerButtons;
    private TextMeshProUGUI explanationText;

    private int correctIndex;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        questionPanel = GameObject.Find("QuestionPanel");
        questionText = GameObject.Find("QuestionText").GetComponent<TextMeshProUGUI>();
        explanationText = GameObject.Find("ExplanationText").GetComponent<TextMeshProUGUI>();

        answerButtons = new Button[4];
        answerButtons[0] = GameObject.Find("ButtonA").GetComponent<Button>();
        answerButtons[1] = GameObject.Find("ButtonB").GetComponent<Button>();
        answerButtons[2] = GameObject.Find("ButtonC").GetComponent<Button>();
        answerButtons[3] = GameObject.Find("ButtonD").GetComponent<Button>();

        questionPanel.SetActive(false);
    }

    public void ShowQuestion(string question, string[] answers, int correct, string explanation)
    {
        questionPanel.SetActive(true);
        questionText.text = question;
        correctIndex = correct;
        explanationText.text = "";
        Time.timeScale = 0f;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].interactable = true;
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = answers[i];
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].image.color = Color.white;
            answerButtons[i].onClick.AddListener(() => OnAnswer(index, explanation));
        }
    }

    void OnAnswer(int index, string explanation)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = false;
        }

        if (index == correctIndex)
        {
            answerButtons[index].image.color = Color.green;
            explanationText.text = "BENER! " + explanation;
            GameManager.instance.AddCorrectAnswer();
        }
        else
        {
            answerButtons[index].image.color = Color.red;
            answerButtons[correctIndex].image.color = Color.green;
            explanationText.text = "SALAH! " + explanation;
        }

        StartCoroutine(CloseAfterDelay(2f));
    }

    IEnumerator CloseAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        questionPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}