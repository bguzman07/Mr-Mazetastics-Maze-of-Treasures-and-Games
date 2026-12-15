using Mono.Cecil.Cil;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis;

public class Man : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Drawing drawcontroll;
    public float speed = 10f;
    public float time;
    public TextMeshProUGUI timerText;

    bool startMovement = false;

    int moveIndex = 0;
    UnityEngine.Vector3[] positions;

    public MinigameCompletion completion;

    private void Start()
    {
        completion = FindAnyObjectByType<MinigameCompletion>();
    }

    private void OnMouseDown()
    {
        drawcontroll.StartLine(transform.position);
    }

    private void OnMouseDrag()
    {
        drawcontroll.UpdateLine();
    }

    private void OnMouseUp()
    {
        positions = new UnityEngine.Vector3[drawcontroll.line.positionCount];
        drawcontroll.line.GetPositions(positions);
        startMovement = true;
        moveIndex = 0;
    }

    private void Update()
    {
        if (time < 5)
        {
            time += Time.deltaTime;
            timerText.text = time.ToString();
        }
        if (time >= 5)
        {
            time = 5;
            timerText.text = "5";
            Debug.Log("Game Over");
            completion.CompleteMinigame(false);
            enabled = false;
            return;
        }

        if (startMovement && positions != null)
        {
            if (moveIndex >= positions.Length)
            {
                startMovement = false;
                return;
            }

            Vector3 currentPosition = positions[moveIndex];

            transform.position = Vector3.MoveTowards(
                transform.position,
                currentPosition,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, currentPosition) <= 0.05f)
            {
                moveIndex++;
            }
        }

        /*
        if (startMovement == true)
        {
            UnityEngine.Vector2 curentPosition = positions[moveIndex];
            transform.position = UnityEngine.Vector2.MoveTowards(transform.position,curentPosition, speed*Time.deltaTime);

            float distance = UnityEngine.Vector2.Distance(curentPosition, transform.position);
            if (distance <= 0.05f)
            {
                moveIndex++;
            }

            if (moveIndex > positions.Length - 1)
            {
                startMovement = false;
            }
        }
        */
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("Yes!");
        completion.CompleteMinigame(true);
    }
}
