using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class Score : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Text scoreText;
    [SerializeField] private Button collectButton;

    private ISaver saver;
    private int currentScore = 0;

    [Inject]
    public void Construct(ISaver saver)
    {
        this.saver = saver;
    }

    private void Awake()
    {
        if (collectButton != null)
            collectButton.onClick.AddListener(CollectScore);
    }

    private void Start()
    {
        LoadScore();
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
        saver.SaveScore(currentScore.ToString());
    }

    public void LoadScore()
    {
        string savedScore = saver.LoadScore();
        if (int.TryParse(savedScore, out int score))
            currentScore = score;
    }
}