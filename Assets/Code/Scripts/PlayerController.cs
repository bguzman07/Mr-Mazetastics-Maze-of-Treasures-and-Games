using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    // input variables
    public InputAction moveAction;
    private Vector2 moveInput;

    // adjustable variables in inspector
    public float moveSpeed = 10;
    public float gridSize = 1;

    // movePoint is what checks for collision before the player moves to a spot, player follows point
    public Transform movePoint;
    public LayerMask whatStopsMovement;

    void Start()
    {
        moveAction.Enable();
        // makes movePoint have no parent
        movePoint.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        // constantly moves player towards movePoint
        moveInput = moveAction.ReadValue<Vector2>();
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        // checks if player is at the movePoint
        if (Vector3.Distance(transform.position, movePoint.position) <= .2f)
        {
            // checks if player is moving horizontal
            if (Mathf.Abs(moveInput.x) == 1f)
            {
                // if movePoint has no collisions in the next spot, sets the position of movePoint to that spot
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(moveInput.x, 0f, 0f), .2f, whatStopsMovement))
                {
                    movePoint.position += new Vector3(moveInput.x * gridSize, 0f, 0f);
                }
            }
            // checks if player is moving vertical
            else if (Mathf.Abs(moveInput.y) == 1f)
            {
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0f, moveInput.y, 0f), .2f, whatStopsMovement))
                {
                    movePoint.position += new Vector3(0f, moveInput.y * gridSize, 0f);
                }
            }
        }
    }
}
