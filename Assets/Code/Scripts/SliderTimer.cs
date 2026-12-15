using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SliderTimer : MonoBehaviour
{
    public float timerLength = 5;
    private bool timerActive = false;
    public UnityEngine.UI.Slider timerSlider;
    public TMP_Text text;
    public MinigameCompletion completion;

    void Start()
    {
        timerActive = true;
        timerSlider.maxValue = timerLength;
        completion = FindAnyObjectByType<MinigameCompletion>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerActive)
        {
            // updates timer every frame
            if (timerLength > 0)
            {
                timerLength -= Time.deltaTime;
                timerSlider.value = timerLength;
                text.text = timerLength.ToString("F2");
            }
            // timer reached 0 so player did not win
            else
            {
                timerActive = false;
                timerSlider.value = 0;
                text.text = "TIMES UP!";
                completion.CompleteMinigame(false);
            }
        }
    }
}
