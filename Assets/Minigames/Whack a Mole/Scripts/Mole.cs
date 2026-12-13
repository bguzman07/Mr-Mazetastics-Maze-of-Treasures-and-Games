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

    [Header("Timing & Scoring")]
    [SerializeField] private float showDuration = 0.2f;
    [SerializeField] private float visibleDuration = 1f;
    [SerializeField] private float minHideTime = 0.75f;
    [SerializeField] private float maxHideTime = 3.0f;
    [Range(0f, 1f)]
    [SerializeField] private float hittableThreshold = 0.7f;
    [SerializeField] private int MrMazePoints = 20;
    [SerializeField] private int SideKickPoints = 10;
    [SerializeField] private float popUpHeight = 2.5f;

    //This will be how the moles are hidden when in hole
    private Vector2 startPosition;
    private Vector2 endPosition;
    private SpriteRenderer spriteRenderer;
    //Mole Parameters
    private bool hittable = false;
    private bool isSideKick = false;
    private bool roundEnded = false;

    private void Awake()
    {
        //recieve references to the components we need
        spriteRenderer = GetComponent<SpriteRenderer>();

        //Use whenever a mole is placed in the Scene/Prefab as its hidden start spot
        startPosition = transform.localPosition;
        endPosition = startPosition + new Vector2(0f, popUpHeight);
    }

    private void OnEnable()
    {
        if (WAM_GameManager.Instance != null)
        {
            WAM_GameManager.Instance.OnRoundEnded += HandleRoundEnded;
        }
    }

    private void OnDisable()
    {
        if (WAM_GameManager.Instance != null)
        {
            WAM_GameManager.Instance.OnRoundEnded -= HandleRoundEnded;
        }
    }

    private void Start()
    {
        transform.localPosition = startPosition;
        StartCoroutine(StartWithDelay());
    }

    private void HandleRoundEnded(bool didWin)
    {
        roundEnded = true;
        hittable = false;
        StopAllCoroutines();
        transform.localPosition = startPosition;
    }

    private IEnumerator StartWithDelay()
    {
        yield return new WaitForSeconds(Random.Range(0f, maxHideTime));
        if (!roundEnded)
        {
            StartCoroutine(ShowHide(startPosition, endPosition));
        }
    }

    private IEnumerator ShowHide(Vector2 start, Vector2 end)
    {
        while (!roundEnded)
        {
            hittable = false;
            //Make sure to start at the start
            transform.localPosition = start;

            //alernate between characters
            isSideKick = Random.value > 0.5f;
            spriteRenderer.sprite = isSideKick ? SideKick_PopUp : MrMaze_PopUp;

            //To show the Mole
            float elapsed = 0f;
            while (elapsed < showDuration)
            {
                float progress = elapsed / showDuration;
                transform.localPosition = Vector2.Lerp(start, end, progress);

                if (progress >= hittableThreshold)
                {
                    hittable = true;
                }

                //Update at max framerate
                elapsed += Time.deltaTime;
                yield return null;
            }

            //Make sure we're exactly at the end
            transform.localPosition = end;
            hittable = true;

            //Wait for duration to pass
            yield return new WaitForSeconds(visibleDuration);

            //Hide the Mole
            elapsed = 0f;
            while (elapsed < showDuration)
            {
                float progress = elapsed / showDuration;
                transform.localPosition = Vector2.Lerp(end, start, progress);

                hittable = (1f - progress) >= hittableThreshold;
                
                //Update at max framerate
                elapsed += Time.deltaTime;
                yield return null;
            }
            hittable = false;
            //Make sure we're exactly back at the start position
            transform.localPosition = start;

            //Optional pause while hidden before popping up again
            yield return new WaitForSeconds(Random.Range(minHideTime, maxHideTime));
        }
    }
    private void OnMouseDown()
    {
        if (!hittable || roundEnded) return;

        hittable = false;
        spriteRenderer.sprite = isSideKick ? SideKick_Whacked : MrMaze_Whacked;

        if (WAM_GameManager.Instance != null)
        {
            int pointsEarned = isSideKick ? SideKickPoints : MrMazePoints;
            WAM_GameManager.Instance.AddScore(pointsEarned);
        }

        if (roundEnded) return;

        //Stop Animation
        StopAllCoroutines();
        StartCoroutine(QuickHide());
    }

    private IEnumerator QuickHide()
    {
        yield return new WaitForSeconds(0.75f);
        // while waiting, it may have spawned again here,
        // so check that hasn't happened before hiding it
        // this will stop it flickering in that case
        Vector2 currentPos = transform.localPosition;
        float elapsed = 0f;
        float quickHideDuration = 0.75f;

        while (elapsed < quickHideDuration)
        {
            transform.localPosition = Vector2.Lerp(currentPos, startPosition, elapsed / quickHideDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = startPosition;
        yield return new WaitForSeconds(Random.Range(minHideTime, maxHideTime));

        if (!roundEnded)
        {
            StartCoroutine(ShowHide(startPosition, endPosition));
        }
    }
}
