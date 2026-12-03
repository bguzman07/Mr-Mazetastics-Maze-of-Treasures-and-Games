using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Drawing : MonoBehaviour
{
    private LineRenderer line;
    private UnityEngine.Vector3 previousPosition;

    public float minDistance = 0.1f;

    private void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 1;
        previousPosition = transform.position;
    }

    private void Update()
    {
        if(Mouse.current.leftButton.isPressed)
        {
            UnityEngine.Vector3 currentPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            currentPosition.z = 0f;

            if (UnityEngine.Vector3.Distance(currentPosition, previousPosition) > minDistance)
            {

                if (previousPosition == transform.position)
                {
                    line.SetPosition(0, currentPosition);
                }
                else
                {
                    line.positionCount++;
                    line.SetPosition(line.positionCount -1, currentPosition);
                }

                previousPosition = currentPosition;
            }
        }
    }
}
