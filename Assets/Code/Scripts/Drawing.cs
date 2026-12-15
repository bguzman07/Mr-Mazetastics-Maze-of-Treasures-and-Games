using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Drawing : MonoBehaviour
{
    public LineRenderer line;
    private UnityEngine.Vector3 previousPosition;

    public float minDistance = 0.1f;
    [SerializeField,Range(0.1f,2f)]
    private float width;

    public Camera drawingCamera;

    private void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 1;
        previousPosition = transform.position;
        line.startWidth = line.endWidth = width;
    }

    public void StartLine(UnityEngine.Vector2 position)
    {
        line.positionCount = 1;
        line.SetPosition(0, position);
    }

    public void UpdateLine()
    {
        if(Mouse.current.leftButton.isPressed)
        {
            //UnityEngine.Vector3 currentPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            UnityEngine.Vector3 mousePosition = Mouse.current.position.ReadValue();

            mousePosition.z = Mathf.Abs(drawingCamera.transform.position.z);

            UnityEngine.Vector3 currentPosition = drawingCamera.ScreenToWorldPoint(mousePosition);
            currentPosition.z = 0f;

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
