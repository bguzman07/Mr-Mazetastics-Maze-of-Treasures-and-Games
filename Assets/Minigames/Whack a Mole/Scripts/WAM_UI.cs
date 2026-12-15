using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using Unity.Tutorials.Editor;

public class WAM_UI : MonoBehaviour
{
    [Header("HUD Texts")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;

    [Header("End Of Round")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text resultText;

    private void OnEnable()
    {
        if (WAM_GameManager.Instance != null)
        {
            WAM_GameManager.Instance.OnScoreChanged += UpdateScoreText;
            WAM_GameManager.Instance.OnTimerChanged += UpdateTimerText;
            WAM_GameManager.Instance.OnRoundEnded += HandleRoundEnded;
        }
    }

    private void OnDisable()
    {
        if (WAM_GameManager.Instance != null)
        {
            WAM_GameManager.Instance.OnScoreChanged -= UpdateScoreText;
            WAM_GameManager.Instance.OnTimerChanged -= UpdateTimerText;
            WAM_GameManager.Instance.OnRoundEnded -= HandleRoundEnded;
        }
    }

    private void Start()
    {
        if (endPanel != null) endPanel.SetActive(false);

        if (WAM_GameManager.Instance != null)
        {
            UpdateScoreText(WAM_GameManager.Instance.Score, WAM_GameManager.Instance.TargetScore);
            UpdateTimerText(WAM_GameManager.Instance.TimeRemaining);
        }
    }

    private void UpdateScoreText(int currentScore, int targetScore)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore} / {targetScore}";
        }
    }

    private void UpdateTimerText(float timeRemaining)
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
        }
    }

    private void HandleRoundEnded(bool didWin)
    {
        if (endPanel != null) endPanel.SetActive(true);

        if (resultText != null && WAM_GameManager.Instance != null)
        {
            int score = WAM_GameManager.Instance.Score;
            int goal = WAM_GameManager.Instance.TargetScore;
            resultText.text = didWin
                ? $"Goal Reached! ({score}/{goal})"
                : $"Time's Up! Needed {goal}, Got {score}.";

        }
    }

}
