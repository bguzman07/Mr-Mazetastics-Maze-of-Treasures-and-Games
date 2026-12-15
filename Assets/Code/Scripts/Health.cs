using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Image[] heartImages;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    private int maxHealth = 3;
    public int CurrentHealth;

    public GameObject deathText;

    void Start()
    {
        CurrentHealth = maxHealth;
        UpdateHearts();
        if (deathText != null)
        {
            deathText.SetActive(false);
        }
    }

    public void TakeDamage()
    {
        CurrentHealth -= 1;
        if (CurrentHealth <= 0)
        {
            heartImages[0].sprite = emptyHeart;
            deathText.SetActive(true);

            Invoke(nameof(RestartScene), 2f);
        } else
        {
            UpdateHearts();
        }
    }

    public void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            int heartStartHealth = i;

            if (CurrentHealth >= heartStartHealth + 1)
            {
                heartImages[i].sprite = fullHeart;
            }
            else
            {
                heartImages[i].sprite = emptyHeart;
            }
        }
    }
    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
