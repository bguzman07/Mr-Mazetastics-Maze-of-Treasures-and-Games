using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Mole : MonoBehaviour
{
    //This will be how the moles are hidden when in hole
    private Vector2 startPosition = new Vector2(0f, -2.56f);
    private Vector2 endPosition = Vector2.zero;
    //How long it takes to show mole
    private float showDuration = 0.5f;
    private float duration = 1f;

    //Actual times and other stuff
    private IEnumerator ShowHide(Vector2 start, Vector2 end)
    {
        //Make sure to start at the start
        transform.localPosition = start;

        //To show the Mole
        float elapsed = 0f;
        while (elapsed < showDuration)
        {
            //Update at max framerate
            elapsed += Time.deltaTime;
            yield return null;
        }

        //Make sure we're exactly at the end
        transform.localPosition = end;

        //Wait for duration to pass
        yield return new WaitForSeconds(duration);

        //Hide the Mole
        elapsed = 0f;
        while (elapsed < showDuration)
        {
            transform.localPosition = Vector2.Lerp(end, start, elapsed / showDuration);
            //Update at max framerate
            elapsed += Time.deltaTime;
            yield return null;
        }
        //Make sure we're exactly back at the start position
        transform.localPosition = start;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        StartCoroutine(ShowHide(startPosition, endPosition));
    }

    // Update is called once per frame
    void Update()
    {

    }
}
