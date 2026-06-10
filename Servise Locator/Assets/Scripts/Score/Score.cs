using UnityEngine;
using UnityEngine.UI;
using System;

public class Score : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Text scoreText; // полное имя
    [SerializeField] private Button collectButton;

    private int currentScore = 0;

    private void Awake()
    {
        if (collectButton != null)
            collectButton.onClick.AddListener(CollectScore);
    }

    private void Start()
    {
        UpdateScoreDisplay();
    }

    private void CollectScore()
    {
        currentScore++;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";
    }

    public void SaveScore()
    {
        var saver = ServiceLocator.Instance.GetService<ISaver>();
        saver.SaveScore(currentScore.ToString());
    }

    public void LoadScore(string value)
    {
        if (int.TryParse(value, out int score))
        {
            currentScore = score;
            UpdateScoreDisplay();
        }
    }
}