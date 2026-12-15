using UnityEngine;
using System;
using Unity.VisualScripting;

public class WAM_GameManager : MonoBehaviour
{
    public static WAM_GameManager Instance { get; private set; }

    [Header("Win Condition & Timer")]
    [SerializeField] private float roundDuration = 45f;
    [SerializeField] private int targetScore = 150;

    public int Score { get; private set; }
    public float TimeRemaining { get; private set; }
    public int TargetScore => targetScore;
    public bool IsRoundOver { get; private set; }
    public bool DidWin { get; private set; }

    public event Action<int, int> OnScoreChanged; // (currentScore, targetScore)
    public event Action<float> OnTimerChanged; //(timeRemaining)
    public event Action<bool> OnRoundEnded; //(didWin)

    private MinigameCompletion completion;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        completion = FindAnyObjectByType<MinigameCompletion>();
        ResetRound();
    }

    private void Update()
    {
        if (IsRoundOver) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            OnTimerChanged?.Invoke(TimeRemaining);
            FinishRound();
            return;
        }
        OnTimerChanged?.Invoke(TimeRemaining);
    }

    public void ResetRound()
    {
        Score = 0;
        TimeRemaining = roundDuration;
        IsRoundOver = false;
        DidWin = false;

        OnScoreChanged?.Invoke(Score, targetScore);
        OnTimerChanged?.Invoke(TimeRemaining);
    }

    public void AddScore(int points)
    {
        if (IsRoundOver) return;

        Score += points;
        OnScoreChanged?.Invoke(Score, targetScore);
    }

    private void FinishRound()
    {
        if (IsRoundOver) return;

        IsRoundOver = true;
        DidWin = Score >= targetScore;
        OnRoundEnded?.Invoke(DidWin);

        if (completion != null)
        {
            completion.CompleteMinigame(DidWin);
        }
    }
}