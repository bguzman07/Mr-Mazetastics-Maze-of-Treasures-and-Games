using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CookieGameScript : MonoBehaviour
{
    public int clicks = 0;
    public TMP_Text cookieText;
    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // When cookie is pressed
    public void ClickCookie()
    {
        clicks += 1;
        cookieText.text = clicks.ToString();
        if (clicks >= 20)
        {
            player.OnMinigameFinished(true);
        }
    }
}
