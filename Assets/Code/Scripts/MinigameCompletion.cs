using UnityEngine;

public class MinigameCompletion : MonoBehaviour
{
    private MinigameManager manager;

    private void Start()
    {
        manager = FindAnyObjectByType<MinigameManager>();
    }

    public void CompleteMinigame(bool playerWon)
    {
        if (manager != null)
        {
            manager.EndMinigame(playerWon);
        }
    }
}
