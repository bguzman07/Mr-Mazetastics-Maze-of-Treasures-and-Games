using System.Collections.Generic;
using Unity.VisualScripting;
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
    public float gameChancePercent = 20;

    // movePoint is what checks for collision before the player moves to a spot, player follows point
    public Transform movePoint;
    public LayerMask whatStopsMovement;
    private bool isMovingHorizontal = false;

    // minigame prefabs
    public List<GameObject> minigamePrefabs;
    private GameObject currentMinigame;
    private bool gameActive = false;

    private Health health;

    void Start()
    {
        moveAction.Enable();
        // makes movePoint have no parent
        movePoint.parent = null;
        health = FindAnyObjectByType<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        // constantly moves player towards movePoint
        moveInput = moveAction.ReadValue<Vector2>();
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        // checks if player is at the movePoint and is not in a minigame (if they're allowed to move)
        if (Vector3.Distance(transform.position, movePoint.position) <= .2f && gameActive == false)
        {
            // checks if player is moving horizontal
            if (Mathf.Abs(moveInput.x) == 1f)
            {
                // if movePoint has no collisions in the next spot, sets the position of movePoint to that spot
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(moveInput.x, 0f, 0f), .2f, whatStopsMovement))
                {
                    movePoint.position += new Vector3(moveInput.x * gridSize, 0f, 0f);

                    // if player makes a turn, it randomly chooses to start a minigame depending on gameChancePercent
                    if (!isMovingHorizontal)
                    {
                        isMovingHorizontal = true;
                        if (Random.Range(0, 100) < gameChancePercent) RandomMinigame();
                    }
                }
            }
            // checks if player is moving vertical
            else if (Mathf.Abs(moveInput.y) == 1f)
            {
                if (!Physics2D.OverlapCircle(movePoint.position + new Vector3(0f, moveInput.y, 0f), .2f, whatStopsMovement))
                {
                    movePoint.position += new Vector3(0f, moveInput.y * gridSize, 0f);

                    if (isMovingHorizontal)
                    {
                        isMovingHorizontal = false;
                        if (Random.Range(0, 100) < gameChancePercent) RandomMinigame();
                    }
                }
            }
        }
    }

    // Starts a random minigame from the prefab list
    void RandomMinigame()
    {
        if (minigamePrefabs.Count == 0) return;

        gameActive = true;
        int randomIndex = Random.Range(0, minigamePrefabs.Count);
        GameObject selectedPrefab = minigamePrefabs[randomIndex];

        currentMinigame = Instantiate(minigamePrefabs[randomIndex]);
    }

    // Is called from the minigame prefab scripts when the player wins or loses and ends the minigame
    public void OnMinigameFinished(bool playerWon)
    {
        if (playerWon)
        {
            Debug.Log("Player won the minigame!");
        }
        else
        {
            Debug.Log("Player lost the minigame!");
            health.TakeDamage();
        }

        // Destroy the minigame clone
        Destroy(currentMinigame);
        gameActive = false;
    }
}
