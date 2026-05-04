using UnityEngine;

public class QuestionZone : MonoBehaviour
{
    public string question;
    public string[] answers = new string[4];
    public int correctIndex;
    public string explanation;

    private bool hasTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player" && !hasTriggered)
        {
            hasTriggered = true;
            GameManager.instance.AddQuestion();
            QuestionUI.instance.ShowQuestion(question, answers, correctIndex, explanation);
        }
    }
}