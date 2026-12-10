using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Mole : MonoBehaviour
{
    [Header("Graphics")]
    [SerializeField] private Sprite MrMaze_PopUp;
    [SerializeField] private Sprite SideKick_PopUp;
    [SerializeField] private Sprite SideKick_Whacked;
    [SerializeField] private Sprite MrMaze_Whacked;

    //This will be how the moles are hidden when in hole
    private Vector2 startPosition = new Vector2(-2.55f, 3.123f);
    private Vector2 endPosition = new Vector2(-2.55f, 1.89f);
    //How long it takes to show mole
    private float showDuration = 1.15f;
    private float duration = 1f;

    private SpriteRenderer spriteRenderer;
    //Mole Parameters
    private bool hittable = true;

    private bool isSideKick = false;

    //Actual times and other stuff
    private IEnumerator ShowHide(Vector2 start, Vector2 end)
    {
        while (true)
        {
            hittable = false;
            //Make sure to start at the start
            transform.localPosition = start;

            //To show the Mole
            float elapsed = 0f;
            while (elapsed < showDuration)
            {
                transform.localPosition = Vector2.Lerp(start, end, elapsed / showDuration);
                //Update at max framerate
                elapsed += Time.deltaTime;
                yield return null;
            }

            //Make sure we're exactly at the end
            transform.localPosition = end;


            //alernate between characters
            isSideKick = !isSideKick;
            hittable = true;
            spriteRenderer.sprite = isSideKick ? SideKick_PopUp : MrMaze_PopUp;

            //Wait for duration to pass
            yield return new WaitForSeconds(duration);

            //Hide the Mole
            hittable = false;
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

            //Optional pause while hidden before popping up again
            yield return new WaitForSeconds(duration);
        }
    }

    private void Awake()
    {
        //recieve references to the components we need
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private IEnumerator QuickHide()
    {
        yield return new WaitForSeconds(0.75f);
        // while waiting, it may have spawned again here,
        // so check that hasn't happened before hiding it
        // this will stop it flickering in that case
        if (!hittable)
        {
            Hide();
            StartCoroutine(ShowHide(startPosition, endPosition));
        }


    }

    public void Hide()
    {
        if (!hittable) return;

        hittable = false;
        spriteRenderer.sprite = isSideKick ? SideKick_Whacked : MrMaze_Whacked;

        StopAllCoroutines();
        StartCoroutine(QuickHide());
    }

    private void OnMouseDown()
    {
        if (!hittable) return;

        spriteRenderer.sprite = isSideKick ? SideKick_Whacked : MrMaze_Whacked;

        //Stop Animation
        StopAllCoroutines();
        StartCoroutine(QuickHide());
        //Turn off Hittable so we can't keep gaining scores by tapping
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
