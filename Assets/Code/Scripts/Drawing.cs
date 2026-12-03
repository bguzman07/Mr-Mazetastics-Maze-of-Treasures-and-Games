using System.Numerics;
using UnityEngine;

public class Drawing : MonoBehaviour
{
    private LineRenderer line;
    private UnityEngine.Vector3 previousPosition;

    public float minDistance = 0.1f;

    private void Start()
    {
        line = GetComponent<LineRenderer>();
        previousPosition = transform.position;
    }

    private void Update()
    {
        if(Input.GetMouseButton(0))
        {
            UnityEngine.Vector3 currentPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            currentPosition.z = 0f;

            if (UnityEngine.Vector3.Distance(currentPosition, previousPosition) > minDistance)
            {
                line.positionCount++;
                line.SetPosition(line.positionCount -1, currentPosition);
                previousPosition = currentPosition;
            }
        }
    }
}
