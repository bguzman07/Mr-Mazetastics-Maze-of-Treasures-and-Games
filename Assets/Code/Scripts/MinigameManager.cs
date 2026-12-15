
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MinigameManager : MonoBehaviour
{
    private string currentMinigame;
    private bool minigameActive = false;

    private Health health;
    private PlayerController playerController;

    private void Start()
    {
        health = FindAnyObjectByType<Health>();
        playerController = FindAnyObjectByType<PlayerController>();
    }

    public void StartMinigame(string sceneName)
    {
        if (minigameActive) return;

        StartCoroutine(LoadMinigame(sceneName));
    }

    IEnumerator LoadMinigame(string sceneName)
    {
        minigameActive = true;
        currentMinigame = sceneName;

        yield return SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Additive
        );
    }

    public void EndMinigame(bool PlayerWon)
    {
        if (!minigameActive) return;

        if (PlayerWon)
        {
            Debug.Log("player won minigame");
        }
        else
        {
            Debug.Log("player lost minigame");
            health.TakeDamage();
        }

        StartCoroutine(UnloadMinigame());
    }

    IEnumerator UnloadMinigame()
    {
        yield return SceneManager.UnloadSceneAsync(currentMinigame);

        Debug.Log("Unloaded minigame: " + currentMinigame);
        Debug.Log("Active EventSystems: " + FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None).Length);

        currentMinigame = null;
        minigameActive = false;
        playerController.gameActive = false;
    }
}
