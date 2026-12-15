using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameObject endText;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            endText.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Player reached the finish!");
        }
    }
}
