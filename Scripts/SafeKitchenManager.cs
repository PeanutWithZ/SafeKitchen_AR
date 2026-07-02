using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SafeKitchenManager : MonoBehaviour
{
    [Header("Info Panel")]
    public TextMeshProUGUI stepTitleText;
    public TextMeshProUGUI stepDescText;

    [Header("Quiz Panel")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI feedbackText;

    [Header("Navigation")]
    public TextMeshProUGUI stepCounterText;
    public TextMeshProUGUI scoreText;

    [Header("Completion")]
    public GameObject completePanel;
    public TextMeshProUGUI completeText;

    private string[] stepTitles = {
        "Hand Washing",
        "Safe Temperature",
        "Cross-Contamination",
        "Personal Hygiene",
        "Food Storage"
    };

    private string[] stepDescriptions = {
        "Wash hands for at least 20 seconds with soap and water before and after handling food.",
        "Keep hot food above 60 degrees C and cold food below 4 degrees C to prevent bacterial growth.",
        "Use separate cutting boards for raw meat and vegetables to avoid cross-contamination.",
        "Wear clean uniform, hair net, and gloves at all times when handling food.",
        "Label and date all stored food. Use the FIFO method: First In, First Out."
    };

    private string[] quizQuestions = {
        "Should you wash hands for at least 20 seconds?",
        "Cold food should be stored below 4 degrees C?",
        "You can use the same board for raw meat and vegetables?",
        "Hair nets are optional for food handlers?",
        "FIFO means First In, First Out?"
    };

    private bool[] correctAnswers = { true, true, false, false, true };

    private int currentStep = 0;
    private int score = 0;
    private bool answered = false;

    void Start()
    {
        score = 0;
        UpdateDisplay();
        scoreText.text = "Score: 0/" + stepTitles.Length;
        if (completePanel != null) completePanel.SetActive(false);
    }

    public void NextStep()
    {
        if (currentStep < stepTitles.Length - 1)
        {
            currentStep++;
            answered = false;
            feedbackText.text = "";
            UpdateDisplay();
        }
        else
        {
            ShowComplete();
        }
    }

    public void PrevStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            answered = false;
            feedbackText.text = "";
            UpdateDisplay();
        }
    }

    public void AnswerTrue()
    {
        if (answered) return;
        CheckAnswer(true);
    }

    public void AnswerFalse()
    {
        if (answered) return;
        CheckAnswer(false);
    }

    private void CheckAnswer(bool userAnswer)
    {
        answered = true;
        if (userAnswer == correctAnswers[currentStep])
        {
            feedbackText.text = "Correct!";
            feedbackText.color = Color.green;
            score++;
            scoreText.text = "Score: " + score + "/" + stepTitles.Length;
        }
        else
        {
            feedbackText.text = "Wrong! Try again.";
            feedbackText.color = Color.red;
        }
        StartCoroutine(ClearFeedback());
    }

    private IEnumerator ClearFeedback()
    {
        yield return new WaitForSeconds(2f);
        answered = false;
    }

    public void ResetAll()
    {
        currentStep = 0;
        answered = false;
        score = 0;
        feedbackText.text = "";
        scoreText.text = "Score: 0/" + stepTitles.Length;
        UpdateDisplay();
        if (completePanel != null) completePanel.SetActive(false);
    }

    private void ShowComplete()
    {
        if (completePanel != null)
        {
            completePanel.SetActive(true);
            completeText.text = "Training Complete!\n\nFinal Score: " + score + "/" + stepTitles.Length;
        }
    }

    private void UpdateDisplay()
    {
        stepTitleText.text = stepTitles[currentStep];
        stepDescText.text = stepDescriptions[currentStep];
        questionText.text = quizQuestions[currentStep];
        stepCounterText.text = "Step " + (currentStep + 1) + "/" + stepTitles.Length;
    }
}